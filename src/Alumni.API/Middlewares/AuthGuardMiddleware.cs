using System.Text.RegularExpressions;

namespace Alumni.API.Middlewares;

/// <summary>
/// AuthGuardMiddleware:
/// Web arayüzündeki korunan rotalar için kimlik doğrulama ve rol bazlı erişim kontrolü uygular.
/// - /api ile başlayan isteklere dokunmaz (JWT Bearer + 401/403 akışını korur).
/// - Giriş yapmadan korunan bir yola erişen kullanıcıyı /Account/Login?returnUrl=... adresine yönlendirir.
/// - Yetkisiz role sahip kullanıcıyı /Account/AccessDenied adresine yönlendirir.
/// </summary>
public class AuthGuardMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuthGuardMiddleware> _logger;

    private static readonly Regex JobApplyPathRegex = new(@"^/job-postings/\d+/apply/?$", RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public AuthGuardMiddleware(RequestDelegate next, ILogger<AuthGuardMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? "/";

        // /api, /swagger ve statik dosya isteklerine dokunma
        if (path.StartsWith("/api", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("/swagger", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("/css", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("/js", StringComparison.OrdinalIgnoreCase) ||
            path.StartsWith("/lib", StringComparison.OrdinalIgnoreCase) ||
            path.Equals("/404", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        var rule = MatchProtectionRule(path);
        if (rule is not null)
        {
            var isAuthenticated = context.User?.Identity?.IsAuthenticated == true;
            if (!isAuthenticated)
            {
                var returnUrl = path + context.Request.QueryString;
                var loginUrl = $"/Account/Login?returnUrl={Uri.EscapeDataString(returnUrl)}";
                _logger.LogInformation("AuthGuard: Girişsiz erişim engellendi ({Path}) -> {LoginUrl}", path, loginUrl);
                context.Response.Redirect(loginUrl);
                return;
            }

            if (rule.AllowedRoles.Length > 0 && !rule.AllowedRoles.Any(r => context.User!.IsInRole(r)))
            {
                _logger.LogWarning("AuthGuard: Yetkisiz rol erişimi engellendi ({User} -> {Path})",
                    context.User?.Identity?.Name ?? "Bilinmeyen", path);
                context.Response.Redirect("/Account/AccessDenied");
                return;
            }
        }

        await _next(context);
    }

    private static RouteProtectionRule? MatchProtectionRule(string path)
    {
        var normalized = path.TrimEnd('/');
        if (string.IsNullOrEmpty(normalized))
            return null;

        // 1. Admin Paneli — sadece Admin
        if (normalized.Equals("/admin", StringComparison.OrdinalIgnoreCase) ||
            normalized.StartsWith("/admin/", StringComparison.OrdinalIgnoreCase))
        {
            return new RouteProtectionRule("Admin");
        }

        // 2. Profil ve Şifre Yönetimi — giriş yapmış tüm roller
        if (normalized.Equals("/account/profile", StringComparison.OrdinalIgnoreCase) ||
            normalized.Equals("/account/changepassword", StringComparison.OrdinalIgnoreCase))
        {
            return new RouteProtectionRule();
        }

        // 3. Başvurular — giriş yapmış tüm roller (Alumni sadece kendi başvurularını görür)
        if (normalized.Equals("/applications", StringComparison.OrdinalIgnoreCase) ||
            normalized.StartsWith("/applications/", StringComparison.OrdinalIgnoreCase))
        {
            return new RouteProtectionRule("Admin", "Academician", "Alumni");
        }

        // 4. İş İlanı Oluşturma — Admin & Academician
        if (normalized.Equals("/job-postings/create", StringComparison.OrdinalIgnoreCase))
        {
            return new RouteProtectionRule("Admin", "Academician");
        }

        // 5. İş İlanına Başvuru — giriş yapmış tüm roller
        if (JobApplyPathRegex.IsMatch(normalized))
        {
            return new RouteProtectionRule("Admin", "Academician", "Alumni");
        }

        // 6. Duyuru Oluşturma / Düzenleme / Silme — Admin & Academician
        if (normalized.Equals("/announcements/create", StringComparison.OrdinalIgnoreCase) ||
            normalized.StartsWith("/announcements/edit/", StringComparison.OrdinalIgnoreCase) ||
            normalized.StartsWith("/announcements/delete/", StringComparison.OrdinalIgnoreCase))
        {
            return new RouteProtectionRule("Admin", "Academician");
        }

        // 7. Kullanıcı Yönetimi (/users)
        if (normalized.Equals("/users/create", StringComparison.OrdinalIgnoreCase) ||
            normalized.StartsWith("/users/edit/", StringComparison.OrdinalIgnoreCase) ||
            normalized.StartsWith("/users/delete/", StringComparison.OrdinalIgnoreCase))
        {
            return new RouteProtectionRule("Admin");
        }

        if (normalized.Equals("/users", StringComparison.OrdinalIgnoreCase) ||
            normalized.StartsWith("/users/", StringComparison.OrdinalIgnoreCase))
        {
            return new RouteProtectionRule("Admin", "Academician");
        }

        return null;
    }

    private sealed record RouteProtectionRule(params string[] AllowedRoles);
}

public static class AuthGuardMiddlewareExtensions
{
    public static IApplicationBuilder UseAuthGuard(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<AuthGuardMiddleware>();
    }
}
