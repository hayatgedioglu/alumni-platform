using System.ComponentModel.DataAnnotations;
using Alumni.Domain.Entities;

namespace Alumni.API.Models;

public class AdminDashboardViewModel
{
    public int TotalUsers { get; set; }
    public int AdminCount { get; set; }
    public int AlumniCount { get; set; }
    public int AcademicianCount { get; set; }
    public int ActiveUsersCount { get; set; }
    public int PassiveUsersCount { get; set; }
    public int TotalJobs { get; set; }
    public int TotalApplications { get; set; }
    public int TotalAnnouncements { get; set; }
    public IEnumerable<User> RecentUsers { get; set; } = Enumerable.Empty<User>();
}

public class AdminUsersViewModel
{
    public IEnumerable<User> Users { get; set; } = Enumerable.Empty<User>();
    public string? Search { get; set; }
    public string? RoleFilter { get; set; }
    public string? StatusFilter { get; set; }
    public int CurrentAdminId { get; set; }
}

public class AdminTestEmailViewModel
{
    [Required(ErrorMessage = "Alıcı e-posta adresi zorunludur.")]
    [EmailAddress(ErrorMessage = "Geçerli bir e-posta adresi giriniz.")]
    [Display(Name = "Alıcı E-Posta Adresi")]
    public string RecipientEmail { get; set; } = string.Empty;

    public bool SendAttempted { get; set; }
    public bool SendSuccess { get; set; }
    public string? ResultMessage { get; set; }
}

public class AdminAuditLogsViewModel
{
    public IReadOnlyList<AuditLog> Logs { get; set; } = Array.Empty<AuditLog>();
    public IReadOnlyList<string> AvailableActions { get; set; } = Array.Empty<string>();
    public string? ActionFilter { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public int TotalCount { get; set; }
    public int TotalPages { get; set; } = 1;
}
