namespace Alumni.Domain.Entities;

/// <summary>
/// Sistem genelindeki güvenlik ve yönetim olaylarını kaydeden denetim kaydı (Audit Log) varlığı.
/// Şifre, token veya gizli bilgi kesinlikle saklanmaz.
/// </summary>
public class AuditLog
{
    public int Id { get; set; }
    public int? UserId { get; set; }
    public string? UserEmail { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? Details { get; set; }
    public string? IpAddress { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
