#if ANDROID
using Android.App;
using Android.Content;
using Android.OS;
using DentalClinic.Mobile.Models;
using DentalClinic.Mobile.Platforms.Android.Notifications;

namespace DentalClinic.Mobile.Services;

public partial class NotificationService
{
    public partial Task EnsurePermissionAsync()
    {
        // Android 13+ requires runtime permission for notifications
        if (Build.VERSION.SdkInt < BuildVersionCodes.Tiramisu)
            return Task.CompletedTask;

        var activity = Microsoft.Maui.ApplicationModel.Platform.CurrentActivity;
        if (activity is null)
            return Task.CompletedTask;

        var granted = AndroidX.Core.Content.ContextCompat.CheckSelfPermission(
            activity,
            Android.Manifest.Permission.PostNotifications) == Android.Content.PM.Permission.Granted;

        if (!granted)
        {
            AndroidX.Core.App.ActivityCompat.RequestPermissions(
                activity,
                new[] { Android.Manifest.Permission.PostNotifications },
                9001);
        }

        return Task.CompletedTask;
    }

    public partial Task ScheduleAppointmentReminderAsync(Appointment appointment, string patientName, string doctorName)
    {
        // 1 day before
        var remindAt = appointment.ScheduledAt.AddDays(-1);
        if (remindAt <= DateTime.Now)
            return Task.CompletedTask;

        var context = Android.App.Application.Context;

        var intent = new Intent(context, typeof(AppointmentReminderReceiver));
        intent.PutExtra(AppointmentReminderReceiver.ExtraId, appointment.Id);
        intent.PutExtra(AppointmentReminderReceiver.ExtraTitle, "Dental Clinic");
        intent.PutExtra(AppointmentReminderReceiver.ExtraMessage,
            $"Reminder: {patientName} - {doctorName} at {appointment.ScheduledAt:yyyy-MM-dd HH:mm}");

        var pending = PendingIntent.GetBroadcast(
            context,
            appointment.Id,
            intent,
            PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);

        var alarm = (AlarmManager?)context.GetSystemService(Android.Content.Context.AlarmService);
        if (alarm is null) return Task.CompletedTask;

        var triggerMs = new DateTimeOffset(remindAt).ToUnixTimeMilliseconds();

        if (Build.VERSION.SdkInt >= BuildVersionCodes.M)
            alarm.SetExactAndAllowWhileIdle(AlarmType.RtcWakeup, triggerMs, pending);
        else
            alarm.SetExact(AlarmType.RtcWakeup, triggerMs, pending);

        return Task.CompletedTask;
    }

    public partial Task CancelAppointmentReminderAsync(int appointmentId)
    {
        var context = Android.App.Application.Context;

        var intent = new Intent(context, typeof(AppointmentReminderReceiver));
        var pending = PendingIntent.GetBroadcast(
            context,
            appointmentId,
            intent,
            PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);

        var alarm = (AlarmManager?)context.GetSystemService(Android.Content.Context.AlarmService);
        alarm?.Cancel(pending);

        return Task.CompletedTask;
    }
}
#endif