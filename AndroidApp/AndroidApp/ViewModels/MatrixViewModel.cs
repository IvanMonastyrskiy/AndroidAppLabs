using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.ObjectModel;
using System.Globalization;

namespace AndroidApp.ViewModels
{
    public partial class MatrixViewModel : NotifyViewModelBase
    {
        private static readonly Random Rng = new();

        public ObservableCollection<CellViewModel> Cells { get; } = new();

        [ObservableProperty] private string rowsText = "4";
        [ObservableProperty] private string columnsText = "4";
        [ObservableProperty] private int rows = 4;
        [ObservableProperty] private int columns = 4;
        [ObservableProperty] private bool startWithOne;
        [ObservableProperty] private string info = "";

        public MatrixViewModel() => Resize(4, 4);

        [RelayCommand]
        private void CreateMatrix()
        {
            if (!TryReadSize(out var r, out var c)) return;
            Resize(r, c);
            Info = "";
        }

        [RelayCommand]
        private void FillRandom()
        {
            if (!EnsureSize()) return;
            foreach (var cell in Cells)
                cell.Text = Rng.Next(0, 10).ToString();
            Info = "Матрица заполнена случайными числами от 0 до 9.";
        }

        [RelayCommand]
        private void FillChessboard()
        {
            if (!EnsureSize()) return;
            int shift = StartWithOne ? 1 : 0;
            for (int r = 0; r < Rows; r++)
                for (int c = 0; c < Columns; c++)
                    Cells[r * Columns + c].Text = ((r + c + shift) % 2).ToString();
            Info = "Матрица заполнена нулями и единицами в шахматном порядке.";
        }

        [RelayCommand]
        private void Check()
        {
            var data = new int[Rows, Columns];
            long sum = 0;
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Columns; c++)
                {
                    var text = (Cells[r * Columns + c].Text ?? "").Trim();
                    if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var v))
                    {
                        ShowNotification("Ошибка ввода",
                            $"Элемент [{r + 1}, {c + 1}] не является целым числом.");
                        return;
                    }
                    data[r, c] = v;
                    sum += v;
                }
            }

            bool chess = data[0, 0] == 0 || data[0, 0] == 1;
            if (chess)
            {
                int first = data[0, 0];
                for (int r = 0; r < Rows && chess; r++)
                    for (int c = 0; c < Columns; c++)
                        if (data[r, c] != (first + r + c) % 2) { chess = false; break; }
            }

            Info = $"Сумма элементов: {sum}. Шахматный порядок 0/1: {(chess ? "да" : "нет")}.";
        }

        [RelayCommand]
        private void Clear()
        {
            Resize(Rows, Columns);
            Info = "";
        }

        private bool EnsureSize()
        {
            if (!TryReadSize(out var r, out var c)) return false;
            if (r != Rows || c != Columns || Cells.Count != r * c) Resize(r, c);
            return true;
        }

        private void Resize(int r, int c)
        {
            Rows = r;
            Columns = c;
            Cells.Clear();
            for (int i = 0; i < r * c; i++) Cells.Add(new CellViewModel());
        }

        private bool TryReadSize(out int r, out int c)
        {
            r = c = 0;
            if (!int.TryParse((RowsText ?? "").Trim(), out r) ||
                !int.TryParse((ColumnsText ?? "").Trim(), out c))
            {
                ShowNotification("Ошибка ввода", "Введите размеры матрицы целыми числами, например 4 и 5.");
                return false;
            }
            if (r < 0 || c < 0)
            {
                ShowNotification("Отрицательное значение", "Размеры матрицы не могут быть отрицательными.");
                return false;
            }
            if (r == 0 || c == 0 || r > 10 || c > 10)
            {
                ShowNotification("Недопустимый размер", "Размеры матрицы должны быть от 1 до 10.");
                return false;
            }
            return true;
        }
    }
}