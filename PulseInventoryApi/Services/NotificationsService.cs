using Microsoft.EntityFrameworkCore;
using PulseInventoryApi.Data;
using PulseInventoryApi.DTOs.Notifications;
using PulseInventoryApi.Infrastructure.Errors;
using PulseInventoryApi.Infrastructure.Pagination;
using PulseInventoryApi.Services.Interfaces;

namespace PulseInventoryApi.Services;

public class NotificationsService : INotificationsService
{
    private readonly AppDbContext _context;

    public NotificationsService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<NotificationDto>> GetForRolesAsync(IReadOnlyCollection<string> roles, int page, int pageSize)
    {
        var query = _context.Notifications
            .AsNoTracking()
            .Where(n => roles.Contains(n.AudienceRole));

        var total = await query.CountAsync();

        var items = await query
            .OrderByDescending(n => n.CreatedAtUtc)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(n => new NotificationDto
            {
                Id = n.Id,
                CreatedAtUtc = n.CreatedAtUtc,
                Type = n.Type,
                Message = n.Message,
                ProductId = n.ProductId,
                IsRead = n.IsRead
            })
            .ToListAsync();

        return new PagedResult<NotificationDto>
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = total,
            Items = items
        };
    }

    public async Task MarkReadAsync(int id, IReadOnlyCollection<string> roles)
    {
        var notification = await _context.Notifications.FirstOrDefaultAsync(n => n.Id == id);
        if (notification == null)
            throw new ApiException(StatusCodes.Status404NotFound, "Notification not found");

        if (!roles.Contains(notification.AudienceRole))
            throw new ApiException(StatusCodes.Status403Forbidden, "Forbidden");

        notification.IsRead = true;
        await _context.SaveChangesAsync();
    }
}
