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
