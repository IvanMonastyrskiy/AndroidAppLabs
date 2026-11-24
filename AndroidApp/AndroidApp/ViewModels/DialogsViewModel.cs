using AndroidApp.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;

namespace AndroidApp.ViewModels
{
    public partial class DialogsViewModel : ViewModelBase
    {
        private static readonly string[] Cities = { "Москва", "Краснодар", "Казань", "Новосибирск" };
        private static readonly string[] Colors = { "Красный", "Зелёный", "Синий", "Жёлтый" };
        private static readonly string[] Hobbies = { "Музыка", "Спорт", "Программирование", "Путешествия" };

        private int _colorIndex;
        private bool[] _hobbyState = new bool[Hobbies.Length];
        private DateTime _date = DateTime.Today;
        private TimeSpan _time = new(12, 0, 0);

        [ObservableProperty] private string result = "Здесь появится результат выбора.";

        private IDialogService? Service()
        {
            var s = PlatformServices.Dialogs;
            if (s == null) Result = "Диалоги Android доступны только на телефоне.";
            return s;
        }

        [RelayCommand]
        private void ShowAlert() =>
            Service()?.ShowAlert("Подтверждение", "Сохранить изменения?",
                button => Result = $"AlertDialog: нажата кнопка «{button}»");

        [RelayCommand]
        private void ShowList() =>
            Service()?.ShowList("Выберите город", Cities,
                i => Result = $"Список: выбран город «{Cities[i]}»");

        [RelayCommand]
        private void ShowSingleChoice() =>
            Service()?.ShowSingleChoice("Любимый цвет", Colors, _colorIndex, i =>
            {
                _colorIndex = i;
                Result = $"Один вариант: выбран цвет «{Colors[i]}»";
            });

        [RelayCommand]
        private void ShowMultiChoice() =>
            Service()?.ShowMultiChoice("Увлечения", Hobbies, _hobbyState, state =>
            {
                _hobbyState = state;
                var chosen = new List<string>();
                for (int i = 0; i < state.Length; i++)
                    if (state[i]) chosen.Add(Hobbies[i]);

                Result = chosen.Count == 0
                    ? "Несколько вариантов: ничего не выбрано"
                    : "Несколько вариантов: " + string.Join(", ", chosen);
            });

        [RelayCommand]
        private void ShowDate() =>
            Service()?.ShowDatePicker(_date, d =>
            {
                _date = d;
                Result = $"Выбрана дата: {d:dd.MM.yyyy}";
            });

        [RelayCommand]
        private void ShowTime() =>
            Service()?.ShowTimePicker(_time, t =>
            {
                _time = t;
                Result = $"Выбрано время: {t:hh\\:mm}";
            });

        [RelayCommand]
        private void ShowCustom() =>
            Service()?.ShowCustom((name, email, subscribe) =>
                Result = $"Свой диалог: имя «{name}», e-mail «{email}», подписка: {(subscribe ? "да" : "нет")}");
    }
}