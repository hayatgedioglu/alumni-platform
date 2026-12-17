using Alumni.DataAccess.Context;
using Alumni.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Alumni.Business.Services;

public class AuditLogService : IAuditLogService
{
    private readonly AlumniDbContext _db;
    private readonly ILogger<AuditLogService> _logger;

    public AuditLogService(AlumniDbContext db, ILogger<AuditLogService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task LogAsync(string action, int? userId, string? userEmail, string? details, string? ipAddress)
    {
        try
        {
            var entry = new AuditLog
            {
                Action = action.Trim(),
                UserId = userId,
                UserEmail = userEmail?.Trim().ToLowerInvariant(),
                Details = details?.Length > 500 ? details[..500] : details,
                IpAddress = ipAddress?.Length > 64 ? ipAddress[..64] : ipAddress,
                CreatedAt = DateTime.UtcNow
            };

            _db.AuditLogs.Add(entry);
            await _db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            // Denetim kaydı hatası ana kullanıcı akışını durdurmamalı
            _logger.LogError(ex, "AuditLog kaydedilirken hata oluştu. Action: {Action}", action);
        }
    }

    public async Task<PagedAuditLogsResult> GetLogsAsync(string? actionFilter, int page = 1, int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 5) pageSize = 5;
        if (pageSize > 100) pageSize = 100;

        var query = _db.AuditLogs.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(actionFilter))
        {
            var filter = actionFilter.Trim();
            query = query.Where(a => a.Action == filter);
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(a => a.CreatedAt)
            .ThenByDescending(a => a.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedAuditLogsResult(items, totalCount, page, pageSize);
    }

    public async Task<IReadOnlyList<string>> GetDistinctActionsAsync()
    {
        return await _db.AuditLogs
            .AsNoTracking()
            .Select(a => a.Action)
            .Distinct()
            .OrderBy(a => a)
            .ToListAsync();
    }
}
