using Android.App;
using Android.Content;
using Android.Widget;

namespace AndroidApp.Android;

[BroadcastReceiver(Enabled = true, Exported = false)]
public class NotificationActionReceiver : BroadcastReceiver
{
    public const string ActionLike = "androidapp.ACTION_LIKE";
    public const string ActionDismiss = "androidapp.ACTION_DISMISS";
    public const string ExtraId = "notification_id";

    public override void OnReceive(Context? context, Intent? intent)
    {
        if (context == null || intent == null) return;

        if (intent.Action == ActionDismiss)
        {
            int id = intent.GetIntExtra(ExtraId, -1);
            var nm = (NotificationManager?)context.GetSystemService(Context.NotificationService);
            nm?.Cancel(id);
            Toast.MakeText(context, "Уведомление закрыто", ToastLength.Short)?.Show();
        }
        else if (intent.Action == ActionLike)
        {
            Toast.MakeText(context, "Вы нажали «Нравится»", ToastLength.Short)?.Show();
        }
    }
}