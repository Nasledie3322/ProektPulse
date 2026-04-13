using PulseInventoryApi.DTOs.Notifications;
using PulseInventoryApi.Infrastructure.Pagination;

namespace PulseInventoryApi.Services.Interfaces;

public interface INotificationsService
{
    Task<PagedResult<NotificationDto>> GetForRolesAsync(IReadOnlyCollection<string> roles, int page, int pageSize);
    Task MarkReadAsync(int id, IReadOnlyCollection<string> roles);
}
