using System.Security.Claims;
using Alumni.API.Models;
using Alumni.Business.Services;
using Alumni.Domain.Entities;
using Alumni.Domain.Interfaces;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Alumni.API.Controllers;

[Route("Account")]
[ApiExplorerSettings(IgnoreApi = true)]
public class AccountController : Controller
{
    private readonly AuthService _authService;
    private readonly IUserRepository _userRepository;
    private readonly IEmailService _emailService;
    private readonly IPasswordResetService _passwordResetService;
    private readonly IAuditLogService _auditLogService;

    public AccountController(
        AuthService authService,
        IUserRepository userRepository,
        IEmailService emailService,
        IPasswordResetService passwordResetService,
        IAuditLogService auditLogService)
    {
        _authService = authService;
        _userRepository = userRepository;
        _emailService = emailService;
        _passwordResetService = passwordResetService;
        _auditLogService = auditLogService;
    }

    /// <summary>GET /Account/Register -> Kayıt sayfası.</summary>
    [HttpGet("Register")]
    [AllowAnonymous]
    public IActionResult Register()
    {
        if (User.Identity?.IsAuthenticated == true)
            return Redirect("/");

        return View("~/Views/Account/Register.cshtml", new RegisterViewModel());
    }

    /// <summary>POST /Account/Register -> Yeni kullanıcı kaydı (varsayılan ve zorunlu rol: Alumni) + hoş geldin maili.</summary>
    [HttpPost("Register")]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register([FromForm] RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View("~/Views/Account/Register.cshtml", model);

        var (user, error) = await _authService.RegisterUserAsync(
            model.FirstName,
            model.LastName,
            model.Email,
            model.Password);

        if (error != null || user == null)
        {
            ModelState.AddModelError(nameof(model.Email), error ?? "Kayıt işlemi sırasında bir hata oluştu.");
            return View("~/Views/Account/Register.cshtml", model);
        }

        await _auditLogService.LogAsync(
            AuditActions.Register,
            user.Id,
            user.Email,
            $"Web üzerinden yeni hesap oluşturuldu. Rol: {user.Role}",
            GetClientIp());

        // Hoş geldin maili gönder (mail gönderilemese bile kayıt işlemi başarılı sayılır)
        var loginUrl = $"{Request.Scheme}://{Request.Host}/Account/Login";
        var fullName = $"{user.FirstName} {user.LastName}";
        await _emailService.SendWelcomeEmailAsync(user.Email, fullName, user.Role.ToString(), loginUrl);

        await SignInUserAsync(user, isPersistent: false);
        TempData["SuccessMessage"] = $"Hoş geldiniz {user.FirstName}! Hesabınız Alumni (Mezun) rolüyle oluşturuldu.";
        return Redirect("/");
    }

    /// <summary>GET /Account/Login -> Giriş sayfası.</summary>
    [HttpGet("Login")]
    [AllowAnonymous]
    public IActionResult Login([FromQuery] string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);
            return Redirect("/");
        }

        return View("~/Views/Account/Login.cshtml", new LoginViewModel { ReturnUrl = returnUrl });
    }

    /// <summary>POST /Account/Login -> Cookie oturumu başlatır.</summary>
    [HttpPost("Login")]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login([FromForm] LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View("~/Views/Account/Login.cshtml", model);

        var user = await _authService.ValidateCredentialsAsync(model.Email, model.Password);
        if (user == null)
        {
            await _auditLogService.LogAsync(
                AuditActions.LoginFailed,
                null,
                model.Email,
                "Web üzerinden başarısız giriş denemesi.",
                GetClientIp());

            // Güvenlik: hangi alanın (e-posta, şifre veya hesap durumu) hatalı olduğu belirtilmez
            ModelState.AddModelError(string.Empty, "E-posta veya şifre hatalı.");
            return View("~/Views/Account/Login.cshtml", model);
        }

        await SignInUserAsync(user, model.RememberMe);
        await _auditLogService.LogAsync(
            AuditActions.LoginSuccess,
            user.Id,
            user.Email,
            $"Web oturumu başlatıldı. Beni hatırla: {(model.RememberMe ? "Evet" : "Hayır")}",
            GetClientIp());

        TempData["SuccessMessage"] = $"Tekrar hoş geldiniz, {user.FirstName} {user.LastName}.";

        if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            return Redirect(model.ReturnUrl);

        return Redirect("/");
    }

    /// <summary>POST /Account/Logout -> Cookie oturumunu sonlandırır.</summary>
    [HttpPost("Logout")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        var userId = GetCurrentUserId();
        var email = User.FindFirstValue(ClaimTypes.Email);

        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        await _auditLogService.LogAsync(
            AuditActions.Logout,
            userId,
            email,
            "Kullanıcı oturumunu kapattı.",
            GetClientIp());

        TempData["SuccessMessage"] = "Oturumunuz güvenli bir şekilde sonlandırıldı.";
        return Redirect("/");
    }

    /// <summary>GET /Account/ForgotPassword -> Şifremi unuttum sayfası.</summary>
    [HttpGet("ForgotPassword")]
    [AllowAnonymous]
    public IActionResult ForgotPassword()
    {
        return View("~/Views/Account/ForgotPassword.cshtml", new ForgotPasswordViewModel());
    }

    /// <summary>POST /Account/ForgotPassword -> Kayıtlı olup olmadığına bakılmaksızın aynı mesajı döner.</summary>
    [HttpPost("ForgotPassword")]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword([FromForm] ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid)
            return View("~/Views/Account/ForgotPassword.cshtml", model);

        var (rawToken, user) = await _passwordResetService.CreateResetTokenAsync(model.Email);

        // Denetim kaydında token kesinlikle yer almaz
        await _auditLogService.LogAsync(
            AuditActions.PasswordResetRequested,
            user?.Id,
            model.Email,
            "Şifre sıfırlama bağlantısı talep edildi.",
            GetClientIp());

        if (rawToken != null && user != null)
        {
            var resetUrl = $"{Request.Scheme}://{Request.Host}/Account/ResetPassword?token={Uri.EscapeDataString(rawToken)}";
            var fullName = $"{user.FirstName} {user.LastName}";
            await _emailService.SendPasswordResetEmailAsync(user.Email, fullName, resetUrl);
        }

        // Kullanıcı varlığını sızdırmamak için her durumda aynı bilgi mesajı gösterilir
        model.Submitted = true;
        return View("~/Views/Account/ForgotPassword.cshtml", model);
    }

    /// <summary>GET /Account/ResetPassword?token=... -> Yeni şifre belirleme sayfası.</summary>
    [HttpGet("ResetPassword")]
    [AllowAnonymous]
    public async Task<IActionResult> ResetPassword([FromQuery] string? token)
    {
        var isValid = !string.IsNullOrWhiteSpace(token) && await _passwordResetService.IsTokenValidAsync(token);
        var vm = new ResetPasswordViewModel
        {
            Token = token ?? string.Empty,
            IsTokenValid = isValid
        };

        return View("~/Views/Account/ResetPassword.cshtml", vm);
    }

    /// <summary>POST /Account/ResetPassword -> Tek kullanımlık token ile şifreyi sıfırlar.</summary>
    [HttpPost("ResetPassword")]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword([FromForm] ResetPasswordViewModel model)
    {
        model.IsTokenValid = !string.IsNullOrWhiteSpace(model.Token) && await _passwordResetService.IsTokenValidAsync(model.Token);
        if (!model.IsTokenValid)
        {
            ModelState.AddModelError(string.Empty, "Şifre sıfırlama bağlantısı geçersiz, daha önce kullanılmış veya süresi dolmuş.");
            return View("~/Views/Account/ResetPassword.cshtml", model);
        }

        if (!ModelState.IsValid)
            return View("~/Views/Account/ResetPassword.cshtml", model);

        var (success, user, error) = await _passwordResetService.ResetPasswordAsync(model.Token, model.NewPassword);
        if (!success || user == null)
        {
            model.IsTokenValid = false;
            ModelState.AddModelError(string.Empty, error ?? "Şifre sıfırlama işlemi tamamlanamadı.");
            return View("~/Views/Account/ResetPassword.cshtml", model);
        }

        await _auditLogService.LogAsync(
            AuditActions.PasswordResetCompleted,
            user.Id,
            user.Email,
            "Şifre sıfırlama bağlantısı ile şifre yenilendi.",
            GetClientIp());

        var loginUrl = $"{Request.Scheme}://{Request.Host}/Account/Login";
        await _emailService.SendPasswordChangedEmailAsync(user.Email, $"{user.FirstName} {user.LastName}", loginUrl);

        TempData["SuccessMessage"] = "Şifreniz başarıyla güncellendi. Yeni şifrenizle giriş yapabilirsiniz.";
        return RedirectToAction(nameof(Login));
    }

    /// <summary>GET /Account/AccessDenied -> Yetkisiz erişim bilgilendirme sayfası.</summary>
    [HttpGet("AccessDenied")]
    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        return View("~/Views/Account/AccessDenied.cshtml");
    }

    /// <summary>GET /Account/Profile -> Giriş yapan kullanıcının kendi profil sayfası.</summary>
    [HttpGet("Profile")]
    [Authorize]
    public async Task<IActionResult> Profile()
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return RedirectToAction(nameof(Login));

        var user = await _userRepository.GetByIdAsync(userId.Value);
        if (user == null || !user.IsActive)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        var vm = MapProfile(user);
        ViewBag.PasswordModel = new ChangePasswordViewModel();
        return View("~/Views/Account/Profile.cshtml", vm);
    }

    /// <summary>POST /Account/Profile -> Kendi ad/soyad bilgilerini günceller.</summary>
    [HttpPost("Profile")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile([FromForm] ProfileViewModel model)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return RedirectToAction(nameof(Login));

        var existing = await _userRepository.GetByIdAsync(userId.Value);
        if (existing == null || !existing.IsActive)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        if (!ModelState.IsValid)
        {
            model.Id = existing.Id;
            model.Email = existing.Email;
            model.Role = existing.Role.ToString();
            model.IsActive = existing.IsActive;
            model.CreatedAt = existing.CreatedAt;
            model.UpdatedAt = existing.UpdatedAt;
            ViewBag.PasswordModel = new ChangePasswordViewModel();
            return View("~/Views/Account/Profile.cshtml", model);
        }

        var (updated, error) = await _authService.UpdateProfileAsync(userId.Value, model.FirstName, model.LastName);
        if (error != null || updated == null)
        {
            TempData["ErrorMessage"] = error ?? "Profil güncellenemedi.";
            return RedirectToAction(nameof(Profile));
        }

        // Oturum claim'lerini güncel isimle yenile
        await SignInUserAsync(updated, isPersistent: false);
        TempData["SuccessMessage"] = "Profil bilgileriniz güncellendi.";
        return RedirectToAction(nameof(Profile));
    }

    /// <summary>POST /Account/ChangePassword -> Mevcut şifre doğrulamalı şifre değiştirme.</summary>
    [HttpPost("ChangePassword")]
    [Authorize]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangePassword([FromForm] ChangePasswordViewModel model)
    {
        var userId = GetCurrentUserId();
        if (userId == null)
            return RedirectToAction(nameof(Login));

        var user = await _userRepository.GetByIdAsync(userId.Value);
        if (user == null || !user.IsActive)
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        if (!ModelState.IsValid)
        {
            ViewBag.PasswordModel = model;
            ViewBag.PasswordErrors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            return View("~/Views/Account/Profile.cshtml", MapProfile(user));
        }

        var (success, error) = await _authService.ChangePasswordAsync(userId.Value, model.CurrentPassword, model.NewPassword);
        if (!success)
        {
            ViewBag.PasswordModel = model;
            ViewBag.PasswordErrors = new List<string> { error ?? "Şifre güncellenemedi." };
            return View("~/Views/Account/Profile.cshtml", MapProfile(user));
        }

        await _auditLogService.LogAsync(
            AuditActions.PasswordChanged,
            user.Id,
            user.Email,
            "Kullanıcı profil sayfasından şifresini güncelledi.",
            GetClientIp());

        var loginUrl = $"{Request.Scheme}://{Request.Host}/Account/Login";
        await _emailService.SendPasswordChangedEmailAsync(user.Email, $"{user.FirstName} {user.LastName}", loginUrl);

        TempData["SuccessMessage"] = "Şifreniz başarıyla güncellendi.";
        return RedirectToAction(nameof(Profile));
    }

    private int? GetCurrentUserId()
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(idClaim, out var id) ? id : null;
    }

    private string? GetClientIp() => HttpContext.Connection.RemoteIpAddress?.ToString();

    private static ProfileViewModel MapProfile(User user) => new()
    {
        Id = user.Id,
        FirstName = user.FirstName,
        LastName = user.LastName,
        Email = user.Email,
        Role = user.Role.ToString(),
        IsActive = user.IsActive,
        CreatedAt = user.CreatedAt,
        UpdatedAt = user.UpdatedAt
    };

    private async Task SignInUserAsync(User user, bool isPersistent)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, $"{user.FirstName} {user.LastName}"),
            new(ClaimTypes.GivenName, user.FirstName),
            new(ClaimTypes.Surname, user.LastName),
            new(ClaimTypes.Email, user.Email),
            new(ClaimTypes.Role, user.Role.ToString())
        };

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        var authProperties = new AuthenticationProperties
        {
            IsPersistent = isPersistent,
            ExpiresUtc = isPersistent
                ? DateTimeOffset.UtcNow.AddDays(14)
                : DateTimeOffset.UtcNow.AddHours(12),
            AllowRefresh = true
        };

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            authProperties);
    }
}
