#if !ANDROID
using DentalClinic.Mobile.Models;

namespace DentalClinic.Mobile.Services;

public partial class NotificationService
{
    public partial Task EnsurePermissionAsync() => Task.CompletedTask;
    public partial Task ScheduleAppointmentReminderAsync(Appointment appointment, string patientName, string doctorName) => Task.CompletedTask;
    public partial Task CancelAppointmentReminderAsync(int appointmentId) => Task.CompletedTask;
}
#endif
