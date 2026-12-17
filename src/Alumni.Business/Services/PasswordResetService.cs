using System.Security.Cryptography;
using System.Text;
using Alumni.DataAccess.Context;
using Alumni.Domain.Entities;
using Alumni.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Alumni.Business.Services;

public class PasswordResetService : IPasswordResetService
{
    private readonly AlumniDbContext _db;
    private readonly IUserRepository _userRepository;

    public PasswordResetService(AlumniDbContext db, IUserRepository userRepository)
    {
        _db = db;
        _userRepository = userRepository;
    }

    public async Task<(string? RawToken, User? User)> CreateResetTokenAsync(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return (null, null);

        var user = await _userRepository.GetByEmailAsync(email);
        if (user == null || !user.IsActive)
            return (null, null);

        var now = DateTime.UtcNow;

        // Kullanıcının eski kullanılmamış tokenlarını geçersiz kıl
        var activeTokens = await _db.PasswordResetTokens
            .Where(t => t.UserId == user.Id && t.UsedAt == null)
            .ToListAsync();

        foreach (var oldToken in activeTokens)
        {
            oldToken.UsedAt = now;
        }

        // Kriptografik olarak güvenli rastgele 32 baytlık URL-safe token üret
        var tokenBytes = RandomNumberGenerator.GetBytes(32);
        var rawToken = Convert.ToBase64String(tokenBytes)
            .Replace("+", "-")
            .Replace("/", "_")
            .TrimEnd('=');

        var tokenHash = ComputeSha256Hex(rawToken);

        var entity = new PasswordResetToken
        {
            UserId = user.Id,
            TokenHash = tokenHash,
            CreatedAt = now,
            ExpiresAt = now.AddHours(1),
            UsedAt = null
        };

        _db.PasswordResetTokens.Add(entity);
        await _db.SaveChangesAsync();

        return (rawToken, user);
    }

    public async Task<bool> IsTokenValidAsync(string rawToken)
    {
        if (string.IsNullOrWhiteSpace(rawToken))
            return false;

        var hash = ComputeSha256Hex(rawToken.Trim());
        var now = DateTime.UtcNow;

        return await _db.PasswordResetTokens
            .Include(t => t.User)
            .AnyAsync(t =>
                t.TokenHash == hash &&
                t.UsedAt == null &&
                t.ExpiresAt > now &&
                t.User.IsActive);
    }

    public async Task<(bool Success, User? User, string? Error)> ResetPasswordAsync(string rawToken, string newPassword)
    {
        if (string.IsNullOrWhiteSpace(rawToken))
            return (false, null, "Geçersiz veya eksik şifre sıfırlama bağlantısı.");

        var hash = ComputeSha256Hex(rawToken.Trim());
        var now = DateTime.UtcNow;

        var tokenEntity = await _db.PasswordResetTokens
            .Include(t => t.User)
            .FirstOrDefaultAsync(t => t.TokenHash == hash);

        if (tokenEntity == null || tokenEntity.UsedAt != null || tokenEntity.ExpiresAt <= now || !tokenEntity.User.IsActive)
            return (false, null, "Şifre sıfırlama bağlantısı geçersiz, daha önce kullanılmış veya süresi dolmuş.");

        // Kullanıcının şifresini güncelle
        tokenEntity.User.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        tokenEntity.User.UpdatedAt = now;

        // Token'ı tek kullanımlık olarak kapat
        tokenEntity.UsedAt = now;

        // Aynı kullanıcıya ait varsa diğer kullanılmamış tokenları da kapat
        var otherTokens = await _db.PasswordResetTokens
            .Where(t => t.UserId == tokenEntity.UserId && t.Id != tokenEntity.Id && t.UsedAt == null)
            .ToListAsync();
        foreach (var other in otherTokens)
        {
            other.UsedAt = now;
        }

        await _db.SaveChangesAsync();
        return (true, tokenEntity.User, null);
    }

    private static string ComputeSha256Hex(string input)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(input));
        return Convert.ToHexString(bytes);
    }
}
