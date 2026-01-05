namespace DentalClinic.Mobile.Models;

public sealed class Appointment : BaseEntity
{
    public int PatientId { get; set; }
    public int DoctorId { get; set; }

    public DateTime ScheduledAt { get; set; } = DateTime.Now.AddDays(1);
    public string Notes { get; set; } = string.Empty;

    // "Scheduled", "Completed", "Canceled"
    public string Status { get; set; } = "Scheduled";
}
