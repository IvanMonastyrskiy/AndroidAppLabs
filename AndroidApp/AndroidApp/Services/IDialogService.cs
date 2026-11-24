using System;

namespace AndroidApp.Services
{
    public interface IDialogService
    {
        void ShowAlert(string title, string message, Action<string> onButton);
        void ShowList(string title, string[] items, Action<int> onSelected);
        void ShowSingleChoice(string title, string[] items, int selected, Action<int> onSelected);
        void ShowMultiChoice(string title, string[] items, bool[] state, Action<bool[]> onSelected);
        void ShowDatePicker(DateTime initial, Action<DateTime> onPicked);
        void ShowTimePicker(TimeSpan initial, Action<TimeSpan> onPicked);
        void ShowCustom(Action<string, string, bool> onSaved);
    }
}