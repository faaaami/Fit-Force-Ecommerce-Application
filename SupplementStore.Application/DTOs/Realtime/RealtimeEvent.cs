namespace SupplementStore.Application.DTOs.Realtime;

// A notification pushed to the store's customers or admins in realtime.
// Type is a stable key the frontend switches on, e.g. "order.placed".
public sealed record RealtimeEvent(string Type, string Title, string Message, object? Data = null);
