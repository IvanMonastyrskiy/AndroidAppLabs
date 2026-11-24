using AndroidApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using static System.Net.Mime.MediaTypeNames;

namespace AndroidApp.ViewModels
{
    public partial class NotificationsViewModel : NotifyViewModelBase
    {
        private const string LongText =
            "Лабораторная работа по разработке Android-приложений включает несколько заданий: " +
            "игру «Пятнашки», калькулятор с настройками, работу с матрицами и создание уведомлений " +
            "различного типа. Это уведомление с длинным текстом: его можно раскрыть жестом вниз, " +
            "и тогда весь текст будет виден целиком.";

        [ObservableProperty] private string title = "Напоминание";
        [ObservableProperty] private string text = "Не забудьте сдать лабораторную работу.";

        private string T => string.IsNullOrWhiteSpace(Title) ? "Заголовок" : Title.Trim();
        private string X => string.IsNullOrWhiteSpace(Text) ? "Текст уведомления" : Text.Trim();

        private INotificationService? GetService()
        {
            var s = PlatformServices.Notifications;
            if (s == null)
            {
                ShowNotification("Недоступно", "Системные уведомления работают только на Android.");
                return null;
            }
            if (!s.EnsurePermission())
            {
                ShowNotification("Нужно разрешение", "Разрешите показ уведомлений и нажмите кнопку ещё раз.");
                return null;
            }
            return s;
        }

        [RelayCommand] private void ShowSimple() => GetService()?.ShowSimple(T, X);
        [RelayCommand] private void ShowWithButtons() => GetService()?.ShowWithButtons(T, X);
        [RelayCommand] private void ShowLongText() => GetService()?.ShowLongText(T, LongText);
        [RelayCommand] private void ShowBigPicture() => GetService()?.ShowBigPicture(T, X);

        [RelayCommand]
        private void ShowInbox() => GetService()?.ShowInbox("Новые сообщения", new[]
        {
            "Дмитро: привет, как лабораторная?",
            "Преподаватель: жду отчёт до пятницы",
            "Староста: тебя отчислили",
            "Банк: у вас сняли 1 млн рублей",
        });

        [RelayCommand] private void CancelAll() => PlatformServices.Notifications?.CancelAll();
    }
}