namespace DentalClinic.Mobile.Models;

public sealed class Doctor : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public string Specialty { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    // Optional link to a user (for doctor login)
    public int? UserId { get; set; }
}
