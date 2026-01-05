using SQLite;

namespace DentalClinic.Mobile.Models;

public sealed class User : BaseEntity
{
    [Unique]
    public string Username { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    // "Admin" or "Doctor"
    public string Role { get; set; } = "Admin";
}
