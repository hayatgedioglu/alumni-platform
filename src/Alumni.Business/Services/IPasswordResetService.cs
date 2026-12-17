using Alumni.Domain.Entities;

namespace Alumni.Business.Services;

/// <summary>
/// Tek kullanımlık ve 1 saat geçerli şifre sıfırlama token yönetimi servisi.
/// </summary>
public interface IPasswordResetService
{
    /// <summary>
    /// Aktif kullanıcı varsa eski kullanılmamış tokenları geçersiz kılar, yeni güvenli token üretir,
    /// veritabanına yalnızca SHA-256 hash'ini kaydeder ve ham token + kullanıcıyı döner.
    /// Kullanıcı yoksa veya pasifse (null, null) döner.
    /// </summary>
    Task<(string? RawToken, User? User)> CreateResetTokenAsync(string email);

    /// <summary>Verilen ham token'ın geçerli, kullanılmamış ve süresi dolmamış olup olmadığını kontrol eder.</summary>
    Task<bool> IsTokenValidAsync(string rawToken);

    /// <summary>Token'ı doğrular, kullanıcının şifresini günceller ve token'ı kullanıldı olarak işaretler.</summary>
    Task<(bool Success, User? User, string? Error)> ResetPasswordAsync(string rawToken, string newPassword);
}
