using Alumni.Business.DTOs.Auth;
using Alumni.Business.Services;
using Microsoft.AspNetCore.Mvc;

namespace Alumni.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;
    private readonly IEmailService _emailService;
    private readonly IAuditLogService _auditLogService;

    public AuthController(
        AuthService authService,
        IEmailService emailService,
        IAuditLogService auditLogService)
    {
        _authService = authService;
        _emailService = emailService;
        _auditLogService = auditLogService;
    }

    /// <summary>Kullanıcı girişi. Başarılı olursa JWT token döner.</summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var result = await _authService.LoginAsync(request);
        if (result == null)
        {
            await _auditLogService.LogAsync(
                AuditActions.LoginFailed,
                null,
                request.Email,
                "API üzerinden başarısız giriş denemesi.",
                HttpContext.Connection.RemoteIpAddress?.ToString());

            return Unauthorized(new { message = "E-posta veya şifre hatalı." });
        }

        await _auditLogService.LogAsync(
            AuditActions.LoginSuccess,
            null,
            result.Email,
            "API (JWT) girişi başarılı.",
            HttpContext.Connection.RemoteIpAddress?.ToString());

        return Ok(result);
    }

    /// <summary>Yeni kullanıcı kaydı. Başarılı olursa JWT token döner (rol her zaman Alumni).</summary>
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var result = await _authService.RegisterAsync(request);
        if (result == null)
            return Conflict(new { message = "Bu e-posta adresi zaten kayıtlı." });

        await _auditLogService.LogAsync(
            AuditActions.Register,
            null,
            result.Email,
            $"API üzerinden yeni hesap oluşturuldu. Rol: {result.Role}",
            HttpContext.Connection.RemoteIpAddress?.ToString());

        // Hoş geldin maili gönder (başarısız olsa bile kayıt başarılı sayılır)
        var loginUrl = $"{Request.Scheme}://{Request.Host}/Account/Login";
        await _emailService.SendWelcomeEmailAsync(result.Email, result.FullName, result.Role, loginUrl);

        return Created(string.Empty, result);
    }
}
