using System.Net.Mime;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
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
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// ── Render / Container PORT Dinleme ──────────────────────────────────
var portEnv = Environment.GetEnvironmentVariable("PORT");
if (!string.IsNullOrWhiteSpace(portEnv))
{
    builder.WebHost.UseUrls($"http://0.0.0.0:{portEnv}");
}

// ── Forwarded Headers (Render HTTPS Reverse Proxy) ───────────────────
builder.Services.Configure<ForwardedHeadersOptions>(options =>
{
    options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
    options.KnownNetworks.Clear();
    options.KnownProxies.Clear();
});

// ── Database (SQLite + Production Varsayılanı /app/data/alumni.db) ───
var envConnectionString = Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection");
string connectionString;
if (!string.IsNullOrWhiteSpace(envConnectionString))
{
    connectionString = envConnectionString;
}
else if (builder.Environment.IsProduction())
{
    connectionString = "Data Source=/app/data/alumni.db";
}
else
{
    connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=alumni.db";
}

// SQLite veritabanı klasörü yoksa otomatik oluştur
var sqliteBuilder = new SqliteConnectionStringBuilder(connectionString);
if (!string.IsNullOrWhiteSpace(sqliteBuilder.DataSource) &&
    !string.Equals(sqliteBuilder.DataSource, ":memory:", StringComparison.OrdinalIgnoreCase))
{
    var dbDirectory = Path.GetDirectoryName(sqliteBuilder.DataSource);
    if (!string.IsNullOrWhiteSpace(dbDirectory) && !Directory.Exists(dbDirectory))
    {
        Directory.CreateDirectory(dbDirectory);
    }
}

builder.Services.AddDbContext<AlumniDbContext>(options =>
    options.UseSqlite(connectionString));

// ── Health Checks (EF Core AlumniDbContext Kontrolü) ─────────────────
builder.Services.AddHealthChecks()
    .AddDbContextCheck<AlumniDbContext>(name: "database");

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
    options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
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

// ── Otomatik Migration, Admin Seed & Başlangıç Kontrolleri ───────────
using (var scope = app.Services.CreateScope())
{
    var startupLogger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");
    var db = scope.ServiceProvider.GetRequiredService<AlumniDbContext>();
    db.Database.Migrate();

    // Admin Seed: Kimlik bilgileri kodda veya appsettings.json'da tutulmaz;
    // AdminSeed__Email ve AdminSeed__Password ortam değişkenlerinden (veya user-secrets'tan) okunur.
    var userRepo = scope.ServiceProvider.GetRequiredService<IUserRepository>();
    var hasAdmin = await userRepo.ExistsAsync(u => u.Role == UserRole.Admin);
    if (!hasAdmin)
    {
        var seedEmail = app.Configuration["AdminSeed:Email"];
        var seedPassword = app.Configuration["AdminSeed:Password"];

        if (!string.IsNullOrWhiteSpace(seedEmail) && !string.IsNullOrWhiteSpace(seedPassword))
        {
            var normalizedEmail = seedEmail.Trim().ToLowerInvariant();
            var existingByEmail = await userRepo.GetByEmailAsync(normalizedEmail);
            if (existingByEmail == null)
            {
                await userRepo.AddAsync(new User
                {
                    FirstName = "Sistem",
                    LastName = "Yöneticisi",
                    Email = normalizedEmail,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword(seedPassword),
                    Role = UserRole.Admin,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                });
                startupLogger.LogInformation("Başlangıç Admin hesabı oluşturuldu: {Email}", normalizedEmail);
            }
        }
        else
        {
            startupLogger.LogWarning("Veritabanında Admin hesabı yok ve AdminSeed:Email / AdminSeed:Password tanımlı değil. Admin seed atlandı.");
        }
    }

    // Mail ayarları eksikse uygulamayı çökertme, yalnızca uyarı logla
    var mailUser = app.Configuration["MailSettings:Username"];
    var mailPass = app.Configuration["MailSettings:Password"];
    if (string.IsNullOrWhiteSpace(mailUser) || string.IsNullOrWhiteSpace(mailPass))
    {
        startupLogger.LogWarning("MailSettings:Username veya MailSettings:Password tanımlı değil. E-posta gönderimi devre dışı kalacaktır.");
    }
}

// ── Pipeline ──────────────────────────────────────────────────────────
// 0. Reverse proxy (Render) X-Forwarded-For / X-Forwarded-Proto başlıkları
app.UseForwardedHeaders();

// 1. 5xx Guardian (Global Exception Handling Middleware & logs/error.logs)
app.UseExceptionGuardian();

// 2. Custom Request Logger Middleware (time | method | route | res type | duration)
app.UseRequestLogger();

// 3. 404 Guardian Middleware (Bulunamayan rotaları yakalar ve JSON / HTML hata döner)
app.UseNotFoundGuardian();

// Swagger UI (/swagger)
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Alumni Platform API v1");
    c.RoutePrefix = "swagger";
});

// Production'da Render HTTPS'i reverse proxy üzerinde yönettiği için redirect döngüsünü önle
if (!app.Environment.IsProduction())
{
    app.UseHttpsRedirection();
}

app.UseStaticFiles();

app.UseCors("AlumniCorsPolicy");
app.UseAuthentication();
app.UseAuthorization();
app.UseAuthGuard();

// Health Check Endpoint (/api/health — giriş gerektirmez, gizli bilgi içermez)
app.MapHealthChecks("/api/health", new HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = MediaTypeNames.Application.Json;
        var payload = new
        {
            status = report.Status.ToString(),
            service = "Alumni Platform",
            checks = report.Entries.ToDictionary(
                e => e.Key,
                e => e.Value.Status.ToString()),
            timestamp = DateTime.UtcNow
        };
        await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }
}).AllowAnonymous();

app.MapControllers();

app.Run();
