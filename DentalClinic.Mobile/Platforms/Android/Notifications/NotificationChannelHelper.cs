using Android.App;
using Android.Content;
using Android.OS;

namespace DentalClinic.Mobile.Platforms.Android.Notifications;

public static class NotificationChannelHelper
{
    public const string ChannelId = "appointments";
    public const string ChannelName = "Appointment reminders";

    public static void EnsureChannel(Context context)
    {
        if (Build.VERSION.SdkInt < BuildVersionCodes.O)
            return;

        var mgr = (NotificationManager?)context.GetSystemService(Context.NotificationService);
        if (mgr is null) return;

        if (mgr.GetNotificationChannel(ChannelId) is not null)
            return;

        var channel = new NotificationChannel(ChannelId, ChannelName, NotificationImportance.Default)
        {
            Description = "Reminders for upcoming appointments"
        };

        mgr.CreateNotificationChannel(channel);
    }
}
