using DentalClinic.Mobile.Models;

namespace DentalClinic.Mobile.Services;

public partial class NotificationService : INotificationService
{
    public partial Task EnsurePermissionAsync();
    public partial Task ScheduleAppointmentReminderAsync(Appointment appointment, string patientName, string doctorName);
    public partial Task CancelAppointmentReminderAsync(int appointmentId);
}
