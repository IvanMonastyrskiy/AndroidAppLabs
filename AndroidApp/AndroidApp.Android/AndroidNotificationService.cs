using Android.App;
using Android.Content;
using Android.Content.PM;
using Android.Graphics;
using Android.OS;
using AndroidApp.Services;
using System.Collections.Generic;

namespace AndroidApp.Android;

public class AndroidNotificationService : INotificationService
{
    private const string ChBasic = "ch_basic";
    private const string ChButtons = "ch_buttons";
    private const string ChRich = "ch_rich";

    private readonly Activity _activity;
    private readonly NotificationManager _nm;
    private int _nextId = 100;

    public AndroidNotificationService(Activity activity)
    {
        _activity = activity;
        _nm = (NotificationManager)activity.GetSystemService(Context.NotificationService)!;
        CreateChannels();
    }
    private void CreateChannels()
    {
        if (Build.VERSION.SdkInt < BuildVersionCodes.O) return;

        var basic = new NotificationChannel(ChBasic, "Обычные", NotificationImportance.Default)
        {
            Description = "Простые уведомления со звуком"
        };

        var buttons = new NotificationChannel(ChButtons, "С кнопками", NotificationImportance.High)
        {
            Description = "Важные уведомления: всплывают, вибрируют, мигают индикатором"
        };
        buttons.EnableVibration(true);
        buttons.SetVibrationPattern(new long[] { 0, 250, 120, 250 });
        buttons.EnableLights(true);

        var rich = new NotificationChannel(ChRich, "Расширенные", NotificationImportance.Default)
        {
            Description = "Длинный текст, картинка, Inbox"
        };

        _nm.CreateNotificationChannels(new List<NotificationChannel> { basic, buttons, rich });
    }
    public bool EnsurePermission()
    {
        if (Build.VERSION.SdkInt < BuildVersionCodes.Tiramisu) return true;

        const string perm = "android.permission.POST_NOTIFICATIONS";
        if (_activity.CheckSelfPermission(perm) == Permission.Granted) return true;

        _activity.RequestPermissions(new[] { perm }, 1001);
        return false;
    }

    public void ShowSimple(string title, string text)
    {
        var b = NewBuilder(ChBasic, title, text);
        _nm.Notify(_nextId++, b.Build());
    }

    public void ShowWithButtons(string title, string text)
    {
        int id = _nextId++;
        var b = NewBuilder(ChButtons, title, text);

        b.AddAction(new Notification.Action.Builder(global::Android.Resource.Drawable.IcMenuShare, "Нравится", ActionIntent(NotificationActionReceiver.ActionLike, id)).Build());

        b.AddAction(new Notification.Action.Builder(global::Android.Resource.Drawable.IcMenuCloseClearCancel, "Закрыть", ActionIntent(NotificationActionReceiver.ActionDismiss, id)).Build());

        _nm.Notify(id, b.Build());
    }

    public void ShowLongText(string title, string text)
    {
        var b = NewBuilder(ChRich, title, "Потяните вниз, чтобы раскрыть");
        var style = new Notification.BigTextStyle();
        style.BigText(text);
        style.SetBigContentTitle(title);
        b.SetStyle(style);
        _nm.Notify(_nextId++, b.Build());
    }

    public void ShowBigPicture(string title, string text)
    {
        var bitmap = CreateDemoBitmap();
        var b = NewBuilder(ChRich, title, text);
        b.SetLargeIcon(bitmap);
        var style = new Notification.BigPictureStyle();
        style.BigPicture(bitmap);
        style.SetBigContentTitle(title);
        style.SetSummaryText(text);
        b.SetStyle(style);
        _nm.Notify(_nextId++, b.Build());
    }

    public void ShowInbox(string title, IReadOnlyList<string> lines)
    {
        var b = NewBuilder(ChRich, title, $"Сообщений: {lines.Count}");
        var style = new Notification.InboxStyle();
        foreach (var line in lines) style.AddLine(line);
        style.SetBigContentTitle(title);
        style.SetSummaryText("Почта");
        b.SetStyle(style);
        b.SetNumber(lines.Count);
        _nm.Notify(_nextId++, b.Build());
    }

    public void CancelAll() => _nm.CancelAll();

    private Notification.Builder NewBuilder(string channel, string title, string text)
    {
        var b = new Notification.Builder(_activity, channel);
        b.SetSmallIcon(global::Android.Resource.Drawable.IcDialogInfo);
        b.SetContentTitle(title);
        b.SetContentText(text);
        b.SetAutoCancel(true);
        b.SetContentIntent(OpenAppIntent());
        return b;
    }

    private PendingIntent OpenAppIntent()
    {
        var intent = new Intent(_activity, typeof(MainActivity));
        intent.SetFlags(ActivityFlags.SingleTop | ActivityFlags.ClearTop);
        return PendingIntent.GetActivity(_activity, 0, intent,
            PendingIntentFlags.Immutable | PendingIntentFlags.UpdateCurrent)!;
    }

    private PendingIntent ActionIntent(string action, int notificationId)
    {
        var intent = new Intent(_activity, typeof(NotificationActionReceiver));
        intent.SetAction(action);
        intent.PutExtra(NotificationActionReceiver.ExtraId, notificationId);

        int requestCode = (notificationId << 1) + (action == NotificationActionReceiver.ActionDismiss ? 1 : 0);
        return PendingIntent.GetBroadcast(_activity, requestCode, intent,
            PendingIntentFlags.Immutable | PendingIntentFlags.UpdateCurrent)!;
    }

    private static Bitmap CreateDemoBitmap()
    {
        var bmp = Bitmap.CreateBitmap(900, 450, Bitmap.Config.Argb8888!)!;
        using var canvas = new Canvas(bmp);
        using var paint = new Paint { AntiAlias = true };

        paint.Color = new Color(21, 101, 192);
        canvas.DrawRect(0f, 0f, 900f, 450f, paint);

        paint.Color = new Color(255, 179, 0);
        canvas.DrawCircle(740f, 130f, 80f, paint);

        paint.Color = Color.White;
        paint.TextSize = 64f;
        canvas.DrawText("Большая картинка", 50f, 330f, paint);

        return bmp;
    }
}