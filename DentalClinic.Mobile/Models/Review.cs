namespace DentalClinic.Mobile.Models;

public sealed class Review : BaseEntity
{
    public int AppointmentId { get; set; }
    public int DoctorId { get; set; }

    public int Rating { get; set; } = 5; // 1..5
    public string Notes { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
