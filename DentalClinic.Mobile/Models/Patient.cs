namespace DentalClinic.Mobile.Models;

public sealed class Patient : BaseEntity
{
    public string FullName { get; set; } = string.Empty;
    public DateTime DateOfBirth { get; set; } = DateTime.Today.AddYears(-20);
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}
