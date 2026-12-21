namespace SupplementStore.Application.DTOs.Admin;

// What the admin panel is allowed to see about a user.
// Never includes the password hash, reset token or refresh tokens.
public class AdminUserDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsBlocked { get; set; }
    public DateTime CreatedAt { get; set; }
}
