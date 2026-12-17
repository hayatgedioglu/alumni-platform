using System.Security.Claims;
using System.Text;
using Alumni.API.Middlewares;
using Alumni.Business.Options;
using Alumni.Business.Services;
using Alumni.DataAccess.Context;
using Alumni.DataAccess.Repositories;
using Alumni.Domain.Entities;
using Alumni.Domain.Enums;
using Alumni.Domain.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// ── Database ──────────────────────────────────────────────────────────
builder.Services.AddDbContext<AlumniDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// ── Repositories (Data Access) ────────────────────────────────────────
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IAlumniRepository, AlumniRepository>();
builder.Services.AddScoped<IAcademicianRepository, AcademicianRepository>();
builder.Services.AddScoped<IEmploymentHistoryRepository, EmploymentHistoryRepository>();

// ── Business Services ────────────────────────────────────────────────
builder.Services.Configure<MailSettings>(builder.Configuration.GetSection(MailSettings.SectionName));
builder.Services.AddScoped<IEmailService, SmtpEmailService>();
builder.Services.AddScoped<IPasswordResetService, PasswordResetService>();
builder.Services.AddScoped<IAuditLogService, AuditLogService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<AlumniService>();
builder.Services.AddScoped<AcademicianService>();
builder.Services.AddSingleton<IInMemoryUserStore, InMemoryUserStore>();
builder.Services.AddSingleton<IAnnouncementStore, InMemoryAnnouncementStore>();

// ── Policy Scheme Authentication (JWT Bearer + Cookie) ────────────────
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secretKey = jwtSettings["SecretKey"]!;
const string PolicySchemeName = "AlumniAuthScheme";

builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = PolicySchemeName;
    options.DefaultAuthenticateScheme = PolicySchemeName;
    options.DefaultChallengeScheme = PolicySchemeName;
})
.AddPolicyScheme(PolicySchemeName, "Bearer JWT or Cookie", options =>
{
    options.ForwardDefaultSelector = context =>
    {
        var authHeader = context.Request.Headers.Authorization.ToString();
        if (!string.IsNullOrWhiteSpace(authHeader) &&
            authHeader.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            return JwtBearerDefaults.AuthenticationScheme;
        }

        return CookieAuthenticationDefaults.AuthenticationScheme;
    };
})
.AddCookie(CookieAuthenticationDefaults.AuthenticationScheme, options =>
{
    options.Cookie.Name = "Alumni.Auth";
    options.Cookie.HttpOnly = true;
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
    options.ExpireTimeSpan = TimeSpan.FromHours(12);
    options.SlidingExpiration = true;

    options.Events = new CookieAuthenticationEvents
    {
        // Kullanıcı pasifleştirildiyse veya rolü değiştiyse oturumu veritabanıyla senkronize tut
        OnValidatePrincipal = async context =>
        {
            var userIdStr = context.Principal?.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out var userId))
            {
                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return;
            }

            var userRepo = context.HttpContext.RequestServices.GetRequiredService<IUserRepository>();
            var dbUser = await userRepo.GetByIdAsync(userId);
            if (dbUser == null || !dbUser.IsActive)
            {
                context.RejectPrincipal();
                await context.HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                return;
            }

            var currentRole = context.Principal?.FindFirstValue(ClaimTypes.Role);
            var currentName = context.Principal?.FindFirstValue(ClaimTypes.Name);
            var expectedName = $"{dbUser.FirstName} {dbUser.LastName}";

            if (!string.Equals(currentRole, dbUser.Role.ToString(), StringComparison.Ordinal) ||
                !string.Equals(currentName, expectedName, StringComparison.Ordinal))
            {
                var updatedClaims = new List<Claim>
                {
                    new(ClaimTypes.NameIdentifier, dbUser.Id.ToString()),
                    new(ClaimTypes.Name, expectedName),
                    new(ClaimTypes.GivenName, dbUser.FirstName),
                    new(ClaimTypes.Surname, dbUser.LastName),
                    new(ClaimTypes.Email, dbUser.Email),
                    new(ClaimTypes.Role, dbUser.Role.ToString())
                };
                var newIdentity = new ClaimsIdentity(updatedClaims, CookieAuthenticationDefaults.AuthenticationScheme);
                context.ReplacePrincipal(new ClaimsPrincipal(newIdentity));
                context.ShouldRenew = true;
            }
        },
        // /api isteklerinde HTML yönlendirme yerine 401/403 döndür
        OnRedirectToLogin = context =>
        {
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                return Task.CompletedTask;
            }

            context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        },
        OnRedirectToAccessDenied = context =>
        {
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                context.Response.StatusCode = StatusCodes.Status403Forbidden;
                return Task.CompletedTask;
            }

            context.Response.Redirect(context.RedirectUri);
            return Task.CompletedTask;
        }
    };
})
.AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidAudience = jwtSettings["Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
        ClockSkew = TimeSpan.Zero
    };
});

builder.Services.AddAuthorization();

// ── CORS ──────────────────────────────────────────────────────────────
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? new[] { "http://localhost:3000" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("AlumniCorsPolicy", policy =>
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// ── Controllers, Views & Swagger ──────────────────────────────────────
builder.Services.AddControllersWithViews();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Alumni Platform API",
        Version = "v1",
        Description = "Üniversite İletişim ve Mezun Takip Platformu REST API"
    });

    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }

    // Swagger'a JWT desteği ekle
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "JWT token'ı girin: Bearer {token}"
    });
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
    });
});

// ─────────────────────────────────────────────────────────────────────
var app = builder.Build();

// Configure the HTTP request pipeline.
// ── Otomatik Migration & Geliştirme Admin Seed ────────────────────────
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AlumniDbContext>();
    db.Database.Migrate();

    // Veritabanında hiç Admin yoksa geliştirme ortamı için varsayılan Admin hesabını oluştur
    var userRepo = scope.ServiceProvider.GetRequiredService<IUserRepository>();
    var hasAdmin = await userRepo.ExistsAsync(u => u.Role == UserRole.Admin);
    if (!hasAdmin)
    {
        await userRepo.AddAsync(new User
        {
            FirstName = "Sistem",
            LastName = "Yöneticisi",
            Email = "admin@alumni.local",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin123!"),
            Role = UserRole.Admin,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        });
    }
}

// ── Pipeline ──────────────────────────────────────────────────────────
// 5xx Guardian (Global Exception Handling Middleware & logs/error.logs) - En başta yer alır
app.UseExceptionGuardian();

// Custom Request Logger Middleware (time | method | route | res type | duration)
app.UseRequestLogger();

// 404 Guardian Middleware (Bulunamayan rotaları yakalar ve JSON / HTML hata döner)
app.UseNotFoundGuardian();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Alumni Platform API v1");
        c.RoutePrefix = "swagger"; // Swagger UI /swagger adresindedir
    });
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseCors("AlumniCorsPolicy");
app.UseAuthentication();
app.UseAuthorization();
app.UseAuthGuard();

app.MapControllers();

app.Run();
