namespace Alumni.Domain.Entities;

/// <summary>
/// Tek kullanımlık ve 1 saat geçerli şifre sıfırlama token kaydı.
/// Güvenlik gereği veritabanında yalnızca token'ın SHA-256 hash değeri saklanır.
/// </summary>
public class PasswordResetToken
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User User { get; set; } = null!;
    public string TokenHash { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public DateTime? UsedAt { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
