using Android.App;
using Android.Text;
using Android.Widget;
using AndroidApp.Services;
using System;

namespace AndroidApp.Android;

public class AndroidDialogService : IDialogService
{
    private readonly Activity _activity;

    public AndroidDialogService(Activity activity) => _activity = activity;

    public void ShowAlert(string title, string message, Action<string> onButton)
    {
        new AlertDialog.Builder(_activity)
            .SetTitle(title)!
            .SetMessage(message)!
            .SetPositiveButton("Да", (s, e) => onButton("Да"))!
            .SetNegativeButton("Нет", (s, e) => onButton("Нет"))!
            .SetNeutralButton("Отмена", (s, e) => onButton("Отмена"))!
            .Show();
    }

    public void ShowList(string title, string[] items, Action<int> onSelected)
    {
        new AlertDialog.Builder(_activity)
            .SetTitle(title)!
            .SetItems(items, (s, e) => onSelected(e.Which))!
            .Show();
    }

    public void ShowSingleChoice(string title, string[] items, int selected, Action<int> onSelected)
    {
        int current = Math.Clamp(selected, 0, items.Length - 1);

        new AlertDialog.Builder(_activity)
            .SetTitle(title)!
            .SetSingleChoiceItems(items, current, (s, e) => current = e.Which)!
            .SetPositiveButton("OK", (s, e) => onSelected(current))!
            .SetNegativeButton("Отмена", (s, e) => { })!
            .Show();
    }

    public void ShowMultiChoice(string title, string[] items, bool[] state, Action<bool[]> onSelected)
    {
        var copy = (bool[])state.Clone();

        new AlertDialog.Builder(_activity)
            .SetTitle(title)!
            .SetMultiChoiceItems(items, copy, (s, e) => copy[e.Which] = e.IsChecked)!
            .SetPositiveButton("OK", (s, e) => onSelected(copy))!
            .SetNegativeButton("Отмена", (s, e) => { })!
            .Show();
    }

    public void ShowDatePicker(DateTime initial, Action<DateTime> onPicked)
    {
        new DatePickerDialog(_activity, (s, e) => onPicked(e.Date),
            initial.Year, initial.Month - 1, initial.Day).Show();
    }

    public void ShowTimePicker(TimeSpan initial, Action<TimeSpan> onPicked)
    {
        new TimePickerDialog(_activity,
            (s, e) => onPicked(new TimeSpan(e.HourOfDay, e.Minute, 0)),
            initial.Hours, initial.Minutes, true).Show();
    }

    public void ShowCustom(Action<string, string, bool> onSaved)
    {
        int pad = (int)(20 * _activity.Resources!.DisplayMetrics!.Density);

        var layout = new LinearLayout(_activity) { Orientation = Orientation.Vertical };
        layout.SetPadding(pad, pad / 2, pad, 0);

        var name = new EditText(_activity) { Hint = "Имя" };
        var email = new EditText(_activity)
        {
            Hint = "E-mail",
            InputType = InputTypes.ClassText | InputTypes.TextVariationEmailAddress
        };
        var subscribe = new CheckBox(_activity) { Text = "Подписаться на новости" };

        layout.AddView(name);
        layout.AddView(email);
        layout.AddView(subscribe);

        new AlertDialog.Builder(_activity)
            .SetTitle("Регистрация")!
            .SetView(layout)!
            .SetPositiveButton("Сохранить", (s, e) =>
                onSaved(name.Text ?? "", email.Text ?? "", subscribe.Checked))!
            .SetNegativeButton("Отмена", (s, e) => { })!
            .Show();
    }
}