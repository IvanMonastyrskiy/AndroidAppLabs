using System;
using System.Collections.Generic;
using System.Text;

namespace AndroidApp.Services
{
    public interface INotificationService
    {
        bool EnsurePermission();
        void ShowSimple(string title, string text);
        void ShowWithButtons(string title, string text);
        void ShowLongText(string title, string text);
        void ShowBigPicture(string title, string text);
        void ShowInbox(string title, IReadOnlyList<string> lines);
        void CancelAll();
    }

    public static class PlatformServices
    {
        public static INotificationService? Notifications { get; set; }
        public static IMapPlatform? Map { get; set; }
        public static IDialogService? Dialogs { get; set; }
        public static IRandomNumberServiceClient? RandomNumbers { get; set; }
    }
}