using Alumni.Domain.Entities;

namespace Alumni.Business.Services;

public static class AuditActions
{
    public const string LoginSuccess = "LoginSuccess";
    public const string LoginFailed = "LoginFailed";
    public const string Logout = "Logout";
    public const string Register = "Register";
    public const string PasswordResetRequested = "PasswordResetRequested";
    public const string PasswordResetCompleted = "PasswordResetCompleted";
    public const string PasswordChanged = "PasswordChanged";
    public const string RoleChanged = "RoleChanged";
    public const string UserStatusChanged = "UserStatusChanged";
    public const string AdminTestEmailSent = "AdminTestEmailSent";
}

public sealed record PagedAuditLogsResult(
    IReadOnlyList<AuditLog> Items,
    int TotalCount,
    int Page,
    int PageSize)
{
    public int TotalPages => Math.Max(1, (int)Math.Ceiling((double)TotalCount / PageSize));
}

/// <summary>
/// Sistem güvenlik ve yönetim olaylarını veritabanına kaydeden denetim kaydı (Audit Log) servisi.
/// Şifre, token veya gizli bilgi asla kaydedilmez.
/// </summary>
public interface IAuditLogService
{
    Task LogAsync(string action, int? userId, string? userEmail, string? details, string? ipAddress);
    Task<PagedAuditLogsResult> GetLogsAsync(string? actionFilter, int page = 1, int pageSize = 20);
    Task<IReadOnlyList<string>> GetDistinctActionsAsync();
}
