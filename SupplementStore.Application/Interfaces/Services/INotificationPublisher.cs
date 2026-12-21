using SupplementStore.Application.DTOs.Realtime;

namespace SupplementStore.Application.Interfaces.Services;

// Stores a notification for its recipients and pushes it live.
// Implementations must never throw: a failed notification must not fail the action that caused it.
public interface INotificationPublisher
{
    Task ToUserAsync(Guid userId, RealtimeEvent evt);
    Task ToAdminsAsync(RealtimeEvent evt);

    // Sends to every customer. Returns how many customers received it.
    Task<int> ToCustomersAsync(RealtimeEvent evt);
}
