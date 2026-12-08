using AndroidAppRomanova.Services;
using System.Collections.Generic;

namespace AndroidAppRomanova.Android;

public sealed class AndroidNotificationService : INotificationService
{
    private const string DefaultChannel = "romanova_default";
    private const string ActionChannel = "romanova_actions";
    private const string RichChannel = "romanova_rich";

    private readonly global::Android.App.Activity _activity;
    private readonly global::Android.App.NotificationManager _manager;
    private int _notificationId = 20;

    public AndroidNotificationService(global::Android.App.Activity activity)
    {
        _activity = activity;
        _manager = (global::Android.App.NotificationManager)
            activity.GetSystemService(global::Android.Content.Context.NotificationService)!;
        RegisterChannels();
    }

    private void RegisterChannels()
    {
        if (global::Android.OS.Build.VERSION.SdkInt < global::Android.OS.BuildVersionCodes.O)
            return;

        var standard = new global::Android.App.NotificationChannel(
            DefaultChannel, "Обычные уведомления",
            global::Android.App.NotificationImportance.Default);

        var actions = new global::Android.App.NotificationChannel(
            ActionChannel, "Уведомления с действиями",
            global::Android.App.NotificationImportance.High);
        actions.EnableVibration(true);
        actions.SetVibrationPattern(new long[] { 0, 180, 100, 180 });
        actions.EnableLights(true);

        var rich = new global::Android.App.NotificationChannel(
            RichChannel, "Расширенные уведомления",
            global::Android.App.NotificationImportance.Default);

        _manager.CreateNotificationChannels(new List<global::Android.App.NotificationChannel>
        {
            standard, actions, rich
        });
    }

    public bool RequestPermissionIfNeeded()
    {
        if (global::Android.OS.Build.VERSION.SdkInt <
            global::Android.OS.BuildVersionCodes.Tiramisu)
            return true;

        const string permission = "android.permission.POST_NOTIFICATIONS";
        if (_activity.CheckSelfPermission(permission) ==
            global::Android.Content.PM.Permission.Granted)
            return true;

        _activity.RequestPermissions(new[] { permission }, 501);
        return false;
    }

    public void ShowBasic(string title, string message)
    {
        _manager.Notify(_notificationId++, CreateBuilder(DefaultChannel, title, message).Build());
    }

    public void ShowActions(string title, string message)
    {
        int id = _notificationId++;
        var builder = CreateBuilder(ActionChannel, title, message);

        builder.AddAction(new global::Android.App.Notification.Action.Builder(
            global::Android.Resource.Drawable.IcMenuShare,
            "Нравится",
            CreateActionIntent(NotificationActionReceiver.LikeAction, id)).Build());

        builder.AddAction(new global::Android.App.Notification.Action.Builder(
            global::Android.Resource.Drawable.IcMenuCloseClearCancel,
            "Закрыть",
            CreateActionIntent(NotificationActionReceiver.CloseAction, id)).Build());

        _manager.Notify(id, builder.Build());
    }

    public void ShowExpandedText(string title, string message)
    {
        var builder = CreateBuilder(RichChannel, title, "Разверните уведомление, чтобы прочитать всё сообщение.");
        var style = new global::Android.App.Notification.BigTextStyle();
        style.BigText(message);
        style.SetBigContentTitle(title);
        builder.SetStyle(style);
        _manager.Notify(_notificationId++, builder.Build());
    }

    public void ShowPicture(string title, string message)
    {
        using var bitmap = MakePreviewImage();
        var builder = CreateBuilder(RichChannel, title, message);
        builder.SetLargeIcon(bitmap);
        var style = new global::Android.App.Notification.BigPictureStyle();
        style.BigPicture(bitmap);
        style.SetBigContentTitle(title);
        style.SetSummaryText(message);
        builder.SetStyle(style);
        _manager.Notify(_notificationId++, builder.Build());
    }

    public void ShowInbox(string title, IReadOnlyList<string> messages)
    {
        var builder = CreateBuilder(RichChannel, title, $"Количество сообщений: {messages.Count}");
        var style = new global::Android.App.Notification.InboxStyle();
        foreach (var item in messages)
            style.AddLine(item);

        style.SetBigContentTitle(title);
        style.SetSummaryText("Список входящих");
        builder.SetNumber(messages.Count);
        builder.SetStyle(style);
        _manager.Notify(_notificationId++, builder.Build());
    }

    public void ClearAll() => _manager.CancelAll();

    private global::Android.App.Notification.Builder CreateBuilder(
        string channel, string title, string message)
    {
        var builder = new global::Android.App.Notification.Builder(_activity, channel);
        builder.SetSmallIcon(global::Android.Resource.Drawable.IcDialogInfo);
        builder.SetContentTitle(title);
        builder.SetContentText(message);
        builder.SetAutoCancel(true);

        var openIntent = new global::Android.Content.Intent(_activity, typeof(MainActivity));
        openIntent.SetFlags(global::Android.Content.ActivityFlags.ClearTop |
                            global::Android.Content.ActivityFlags.SingleTop);
        var pending = global::Android.App.PendingIntent.GetActivity(
            _activity, 0, openIntent,
            global::Android.App.PendingIntentFlags.Immutable |
            global::Android.App.PendingIntentFlags.UpdateCurrent);
        builder.SetContentIntent(pending);

        return builder;
    }

    private global::Android.App.PendingIntent CreateActionIntent(string action, int id)
    {
        var intent = new global::Android.Content.Intent(_activity, typeof(NotificationActionReceiver));
        intent.SetAction(action);
        intent.PutExtra(NotificationActionReceiver.NotificationKey, id);

        int requestCode = id * 3 + (action == NotificationActionReceiver.CloseAction ? 1 : 0);
        return global::Android.App.PendingIntent.GetBroadcast(
            _activity, requestCode, intent,
            global::Android.App.PendingIntentFlags.Immutable |
            global::Android.App.PendingIntentFlags.UpdateCurrent)!;
    }

    private static global::Android.Graphics.Bitmap MakePreviewImage()
    {
        var bitmap = global::Android.Graphics.Bitmap.CreateBitmap(
            840, 420, global::Android.Graphics.Bitmap.Config.Argb8888!)!;
        using var canvas = new global::Android.Graphics.Canvas(bitmap);
        using var paint = new global::Android.Graphics.Paint { AntiAlias = true };

        paint.Color = new global::Android.Graphics.Color(28, 54, 92);
        canvas.DrawRect(0, 0, 840, 420, paint);

        paint.Color = new global::Android.Graphics.Color(255, 190, 75);
        canvas.DrawCircle(690, 115, 72, paint);

        paint.Color = global::Android.Graphics.Color.White;
        paint.TextSize = 55;
        canvas.DrawText("Android уведомление", 38, 330, paint);

        return bitmap;
    }
}