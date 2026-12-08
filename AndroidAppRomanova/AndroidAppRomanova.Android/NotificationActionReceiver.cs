using AndroidAppRomanova.Android;

namespace AndroidAppRomanova.Android;

[global::Android.App.BroadcastReceiver(Enabled = true, Exported = false)]
public sealed class NotificationActionReceiver : global::Android.Content.BroadcastReceiver
{
    public const string LikeAction = "romanova.notification.LIKE";
    public const string CloseAction = "romanova.notification.CLOSE";
    public const string NotificationKey = "notification_key";

    public override void OnReceive(global::Android.Content.Context? context,
        global::Android.Content.Intent? intent)
    {
        if (context == null || intent == null)
            return;

        if (intent.Action == CloseAction)
        {
            int id = intent.GetIntExtra(NotificationKey, -1);
            var manager = (global::Android.App.NotificationManager?)
                context.GetSystemService(global::Android.Content.Context.NotificationService);
            manager?.Cancel(id);
            global::Android.Widget.Toast.MakeText(context, "Уведомление закрыто",
                global::Android.Widget.ToastLength.Short)?.Show();
        }
        else if (intent.Action == LikeAction)
        {
            global::Android.Widget.Toast.MakeText(context, "Отмечено: нравится",
                global::Android.Widget.ToastLength.Short)?.Show();
        }
    }
}