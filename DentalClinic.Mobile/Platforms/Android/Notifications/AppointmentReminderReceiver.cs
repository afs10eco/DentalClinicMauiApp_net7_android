using Android.App;
using Android.Content;
using AndroidX.Core.App;

namespace DentalClinic.Mobile.Platforms.Android.Notifications;

[BroadcastReceiver(Enabled = true, Exported = true)]
public class AppointmentReminderReceiver : BroadcastReceiver
{
    public const string ExtraTitle = "title";
    public const string ExtraMessage = "message";
    public const string ExtraId = "id";

    public override void OnReceive(Context? context, Intent? intent)
    {
        if (context is null || intent is null) return;

        NotificationChannelHelper.EnsureChannel(context);

        var title = intent.GetStringExtra(ExtraTitle) ?? "Dental Clinic";
        var message = intent.GetStringExtra(ExtraMessage) ?? "You have an appointment tomorrow.";
        var id = intent.GetIntExtra(ExtraId, 0);

        var tapIntent = context.PackageManager?.GetLaunchIntentForPackage(context.PackageName);
        var pendingTap = PendingIntent.GetActivity(
            context,
            1000 + id,
            tapIntent,
            PendingIntentFlags.UpdateCurrent | PendingIntentFlags.Immutable);

        var notification = new NotificationCompat.Builder(context, NotificationChannelHelper.ChannelId)
            .SetContentTitle(title)
            .SetContentText(message)
            .SetSmallIcon(Resource.Mipmap.appicon)
            .SetAutoCancel(true)
            .SetContentIntent(pendingTap)
            .Build();

        NotificationManagerCompat.From(context).Notify(2000 + id, notification);
    }
}
