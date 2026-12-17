using System.Security.Claims;
using Alumni.API.Models;
using Alumni.Business.Services;
using Alumni.DataAccess.Context;
using Alumni.Domain.Enums;
using Alumni.Domain.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Alumni.API.Controllers;

[Route("Admin")]
[Authorize(Roles = "Admin")]
[ApiExplorerSettings(IgnoreApi = true)]
public class AdminController : Controller
{
    private readonly IUserRepository _userRepository;
    private readonly AlumniDbContext _db;
    private readonly IAnnouncementStore _announcementStore;
    private readonly IEmailService _emailService;
    private readonly IAuditLogService _auditLogService;

    public AdminController(
        IUserRepository userRepository,
        AlumniDbContext db,
        IAnnouncementStore announcementStore,
        IEmailService emailService,
        IAuditLogService auditLogService)
    {
        _userRepository = userRepository;
        _db = db;
        _announcementStore = announcementStore;
        _emailService = emailService;
        _auditLogService = auditLogService;
    }

    /// <summary>GET /Admin -> Yönetici özet paneli.</summary>
    [HttpGet("")]
    [HttpGet("Index")]
    public async Task<IActionResult> Index()
    {
        var allUsers = (await _userRepository.GetAllAsync()).ToList();

        var vm = new AdminDashboardViewModel
        {
            TotalUsers = allUsers.Count,
            AdminCount = allUsers.Count(u => u.Role == UserRole.Admin),
            AlumniCount = allUsers.Count(u => u.Role == UserRole.Alumni),
            AcademicianCount = allUsers.Count(u => u.Role == UserRole.Academician),
            ActiveUsersCount = allUsers.Count(u => u.IsActive),
            PassiveUsersCount = allUsers.Count(u => !u.IsActive),
            TotalJobs = await _db.JobPostings.CountAsync(),
            TotalApplications = await _db.JobApplications.CountAsync(),
            TotalAnnouncements = _announcementStore.GetAll().Count(),
            RecentUsers = allUsers.OrderByDescending(u => u.CreatedAt).Take(5).ToList()
        };

        return View("~/Views/Admin/Index.cshtml", vm);
    }

    /// <summary>GET /Admin/Users -> Kullanıcı, rol ve durum yönetimi.</summary>
    [HttpGet("Users")]
    public async Task<IActionResult> Users([FromQuery] string? search, [FromQuery] string? role, [FromQuery] string? status)
    {
        var users = (await _userRepository.GetAllAsync()).AsEnumerable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var q = search.Trim().ToLowerInvariant();
            users = users.Where(u =>
                u.FirstName.ToLowerInvariant().Contains(q) ||
                u.LastName.ToLowerInvariant().Contains(q) ||
                $"{u.FirstName} {u.LastName}".ToLowerInvariant().Contains(q) ||
                u.Email.ToLowerInvariant().Contains(q));
        }

        if (!string.IsNullOrWhiteSpace(role) && Enum.TryParse<UserRole>(role, ignoreCase: true, out var parsedRole))
        {
            users = users.Where(u => u.Role == parsedRole);
        }

        if (string.Equals(status, "active", StringComparison.OrdinalIgnoreCase))
        {
            users = users.Where(u => u.IsActive);
        }
        else if (string.Equals(status, "passive", StringComparison.OrdinalIgnoreCase))
        {
            users = users.Where(u => !u.IsActive);
        }

        var vm = new AdminUsersViewModel
        {
            Users = users.OrderByDescending(u => u.CreatedAt).ToList(),
            Search = search,
            RoleFilter = role,
            StatusFilter = status,
            CurrentAdminId = GetCurrentAdminId()
        };

        return View("~/Views/Admin/Users.cshtml", vm);
    }

    /// <summary>POST /Admin/Users/{id}/role -> Kullanıcının rolünü değiştirir.</summary>
    [HttpPost("Users/{id:int}/role")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(int id, [FromForm] UserRole role)
    {
        var currentAdminId = GetCurrentAdminId();
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null)
        {
            TempData["ErrorMessage"] = $"#{id} numaralı kullanıcı bulunamadı.";
            return RedirectToAction(nameof(Users));
        }

        if (user.Id == currentAdminId && role != UserRole.Admin)
        {
            TempData["ErrorMessage"] = "Kendi yönetici rolünüzü düşüremezsiniz.";
            return RedirectToAction(nameof(Users));
        }

        if (!Enum.IsDefined(typeof(UserRole), role))
        {
            TempData["ErrorMessage"] = "Geçersiz rol seçimi.";
            return RedirectToAction(nameof(Users));
        }

        var previousRole = user.Role;
        user.Role = role;
        user.UpdatedAt = DateTime.UtcNow;
        await _userRepository.UpdateAsync(user);

        await _auditLogService.LogAsync(
            AuditActions.RoleChanged,
            currentAdminId,
            GetCurrentAdminEmail(),
            $"Hedef kullanıcı: {user.Email} (#{user.Id}) | {previousRole} -> {role}",
            GetClientIp());

        TempData["SuccessMessage"] = $"{user.FirstName} {user.LastName} kullanıcısının rolü '{role}' olarak güncellendi.";
        return RedirectToAction(nameof(Users));
    }

    /// <summary>POST /Admin/Users/{id}/toggle-active -> Kullanıcıyı aktif veya pasif yapar.</summary>
    [HttpPost("Users/{id:int}/toggle-active")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var currentAdminId = GetCurrentAdminId();
        var user = await _userRepository.GetByIdAsync(id);
        if (user == null)
        {
            TempData["ErrorMessage"] = $"#{id} numaralı kullanıcı bulunamadı.";
            return RedirectToAction(nameof(Users));
        }

        if (user.Id == currentAdminId && user.IsActive)
        {
            TempData["ErrorMessage"] = "Kendi hesabınızı pasif duruma alamazsınız.";
            return RedirectToAction(nameof(Users));
        }

        user.IsActive = !user.IsActive;
        user.UpdatedAt = DateTime.UtcNow;
        await _userRepository.UpdateAsync(user);

        var durum = user.IsActive ? "Aktif" : "Pasif";
        await _auditLogService.LogAsync(
            AuditActions.UserStatusChanged,
            currentAdminId,
            GetCurrentAdminEmail(),
            $"Hedef kullanıcı: {user.Email} (#{user.Id}) | Yeni durum: {durum}",
            GetClientIp());

        TempData["SuccessMessage"] = $"{user.FirstName} {user.LastName} hesabı {durum.ToLowerInvariant()} duruma getirildi.";
        return RedirectToAction(nameof(Users));
    }

    /// <summary>GET /Admin/MailTest -> Admin test e-postası gönderim sayfası.</summary>
    [HttpGet("MailTest")]
    public IActionResult MailTest()
    {
        return View("~/Views/Admin/MailTest.cshtml", new AdminTestEmailViewModel());
    }

    /// <summary>POST /Admin/MailTest -> Girilen adrese test e-postası gönderir ve sonucu gösterir.</summary>
    [HttpPost("MailTest")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MailTest([FromForm] AdminTestEmailViewModel model)
    {
        if (!ModelState.IsValid)
            return View("~/Views/Admin/MailTest.cshtml", model);

        var adminEmail = GetCurrentAdminEmail() ?? "admin@alumni.local";
        var result = await _emailService.SendTestEmailAsync(model.RecipientEmail, adminEmail);

        await _auditLogService.LogAsync(
            AuditActions.AdminTestEmailSent,
            GetCurrentAdminId(),
            adminEmail,
            $"Alıcı: {model.RecipientEmail} | Sonuç: {(result.Success ? "Başarılı" : "Başarısız")}",
            GetClientIp());

        model.SendAttempted = true;
        model.SendSuccess = result.Success;
        model.ResultMessage = result.Success
            ? $"Test e-postası '{model.RecipientEmail}' adresine başarıyla gönderildi."
            : result.ErrorMessage ?? "E-posta gönderilemedi.";

        return View("~/Views/Admin/MailTest.cshtml", model);
    }

    /// <summary>GET /Admin/AuditLogs -> Denetim kayıtları listesi (filtre + sayfalama).</summary>
    [HttpGet("AuditLogs")]
    public async Task<IActionResult> AuditLogs([FromQuery] string? actionFilter, [FromQuery] int page = 1)
    {
        const int pageSize = 20;
        var paged = await _auditLogService.GetLogsAsync(actionFilter, page, pageSize);
        var distinctActions = await _auditLogService.GetDistinctActionsAsync();

        var vm = new AdminAuditLogsViewModel
        {
            Logs = paged.Items,
            AvailableActions = distinctActions,
            ActionFilter = actionFilter,
            Page = paged.Page,
            PageSize = paged.PageSize,
            TotalCount = paged.TotalCount,
            TotalPages = paged.TotalPages
        };

        return View("~/Views/Admin/AuditLogs.cshtml", vm);
    }

    private int GetCurrentAdminId()
    {
        var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(idClaim, out var id) ? id : 0;
    }

    private string? GetCurrentAdminEmail() => User.FindFirstValue(ClaimTypes.Email);

    private string? GetClientIp() => HttpContext.Connection.RemoteIpAddress?.ToString();
}
