using Android.App;
using Android.Appwidget;
using Android.Content;
using Android.Graphics;
using Android.Widget;

namespace AndroidApp.Android;

[BroadcastReceiver(Label = "Мой виджет", Exported = true)]
[IntentFilter(new[] { AppWidgetManager.ActionAppwidgetUpdate })]
[MetaData("android.appwidget.provider", Resource = "@xml/app_widget_info")]
public class MyWidgetProvider : AppWidgetProvider
{
    private const string ActionBackgroundClick = "androidapp.ACTION_BACKGROUND_CLICK";
    private const string PrefsName = "widget_prefs";
    private const string KeyColor = "color_index";

    private static readonly string[] Names = { "Синий", "Зелёный", "Оранжевый", "Фиолетовый" };
    private static readonly string[] Colors = { "", "#2E7D32", "#EF6C00", "#6A1B9A" };

    public override void OnUpdate(Context? context, AppWidgetManager? appWidgetManager, int[]? appWidgetIds)
    {
        if (context == null || appWidgetManager == null || appWidgetIds == null) return;

        foreach (var id in appWidgetIds)
            appWidgetManager.UpdateAppWidget(id, BuildViews(context, id));
    }

    public override void OnReceive(Context? context, Intent? intent)
    {
        base.OnReceive(context, intent);
        if (context == null || intent?.Action != ActionBackgroundClick) return;

        int id = intent.GetIntExtra(AppWidgetManager.ExtraAppwidgetId, AppWidgetManager.InvalidAppwidgetId);
        if (id == AppWidgetManager.InvalidAppwidgetId) return;

        var prefs = context.GetSharedPreferences(PrefsName, FileCreationMode.Private)!;
        int next = (prefs.GetInt(KeyColor, 0) + 1) % Colors.Length;
        prefs.Edit()!.PutInt(KeyColor, next)!.Apply();

        AppWidgetManager.GetInstance(context)!.UpdateAppWidget(id, BuildViews(context, id));
    }

    private static RemoteViews BuildViews(Context context, int appWidgetId)
    {
        var views = new RemoteViews(context.PackageName!, Resource.Layout.widget_layout);

        var prefs = context.GetSharedPreferences(PrefsName, FileCreationMode.Private)!;
        int index = prefs.GetInt(KeyColor, 0);

        if (index == 0)
            views.SetInt(Resource.Id.widget_text, "setBackgroundResource", Resource.Drawable.widget_background);
        else
            views.SetInt(Resource.Id.widget_text, "setBackgroundColor", Color.ParseColor(Colors[index]).ToArgb());

        views.SetTextViewText(Resource.Id.widget_text, "Мой виджет\nЦвет: " + Names[index]);

        var click = new Intent(context, typeof(MyWidgetProvider));
        click.SetAction(ActionBackgroundClick);
        click.PutExtra(AppWidgetManager.ExtraAppwidgetId, appWidgetId);

        var pending = PendingIntent.GetBroadcast(context, appWidgetId, click,
            PendingIntentFlags.Immutable | PendingIntentFlags.UpdateCurrent);
        views.SetOnClickPendingIntent(Resource.Id.widget_layout, pending);

        return views;
    }
}