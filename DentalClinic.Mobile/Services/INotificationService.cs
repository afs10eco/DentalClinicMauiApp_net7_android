using DentalClinic.Mobile.Models;

namespace DentalClinic.Mobile.Services;

public interface INotificationService
{
    Task EnsurePermissionAsync();
    Task ScheduleAppointmentReminderAsync(Appointment appointment, string patientName, string doctorName);
    Task CancelAppointmentReminderAsync(int appointmentId);
}
