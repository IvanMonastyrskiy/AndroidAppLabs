using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;

namespace AndroidApp.ViewModels
{

    public partial class GameViewModel : NotifyViewModelBase
    {
        private static readonly Random Rng = new();

        private static readonly IBrush EmptyBrush = Brushes.Transparent;
        private static readonly IBrush NormalBrush = new SolidColorBrush(Color.Parse("#E0E0E0"));
        private static readonly IBrush MovableBrush = new SolidColorBrush(Color.Parse("#A5D6A7"));
        private static readonly IBrush LastBrush = new SolidColorBrush(Color.Parse("#FFB74D"));

        private int[] _board = Array.Empty<int>();
        private int _lastIndex = -1;

        public ObservableCollection<TileViewModel> Tiles { get; } = new();

        [ObservableProperty] private string length = "4";
        [ObservableProperty] private string height = "4";
        [ObservableProperty] private string customLayout = "";
        [ObservableProperty] private int columns = 4;
        [ObservableProperty] private int rows = 4;
        [ObservableProperty] private int moves;

        public GameViewModel() => StartNew(4, 4, null);

        [RelayCommand]
        private void CreateRandom()
        {
            if (!TryReadSize(out var c, out var r)) return;
            StartNew(c, r, null);
        }

        [RelayCommand]
        private void ApplyLayout()
        {
            if (!TryReadSize(out var c, out var r)) return;
            if (!TryParseLayout(c, r, out var board)) return;
            StartNew(c, r, board);
        }

        [RelayCommand]
        private void Clear()
        {
            Length = "";
            Height = "";
            CustomLayout = "";
        }
        private bool TryReadSize(out int cols, out int rowsCount)
        {
            cols = rowsCount = 0;
            var textLength = (Length ?? "").Trim().Replace(',', '.');
            var textHeight = (Height ?? "").Trim().Replace(',', '.');

            if (!double.TryParse(textLength, NumberStyles.Float, CultureInfo.InvariantCulture, out var l))
            {
                ShowNotification("Ошибка ввода", "Введите длину числом, например 4");
                return false;
            }
            if (!double.TryParse(textHeight, NumberStyles.Float, CultureInfo.InvariantCulture, out var h))
            {
                ShowNotification("Ошибка ввода", "Введите высоту числом, например 4");
                return false;
            }
            if (l < 0 || h < 0)
            {
                ShowNotification("Отрицательное значение", "Длина и высота не могут быть отрицательными.");
                return false;
            }
            if (l == 0 || h == 0)
            {
                ShowNotification("Нулевое значение", "Длина и высота должны быть больше нуля.");
                return false;
            }
            if (l != Math.Floor(l) || h != Math.Floor(h))
            {
                ShowNotification("Дробное значение", "Размеры поля должны быть целыми числами.");
                return false;
            }
            if (l < 2 || h < 2 || l > 6 || h > 6)
            {
                ShowNotification("Недопустимый размер", "Размеры поля должны быть от 2 до 6.");
                return false;
            }

            cols = (int)l;
            rowsCount = (int)h;
            return true;
        }

        private bool TryParseLayout(int c, int r, out int[] board)
        {
            board = Array.Empty<int>();
            int n = c * r;
            var parts = (CustomLayout ?? "").Split(new[] { ' ', ',', ';', '\n', '\t' },
                StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length != n)
            {
                ShowNotification("Неверная расстановка", $"Нужно ввести ровно {n} чисел (0 — пустая клетка).");
                return false;
            }

            var result = new int[n];
            var seen = new bool[n];
            for (int i = 0; i < n; i++)
            {
                if (!int.TryParse(parts[i], out var v) || v < 0 || v >= n || seen[v])
                {
                    ShowNotification("Неверная расстановка", $"Числа должны быть от 0 до {n - 1} и не повторяться.");
                    return false;
                }
                seen[v] = true;
                result[i] = v;
            }

            if (!IsSolvable(result, c, r))
            {
                ShowNotification("Нерешаемая расстановка", "Из такой расстановки поле собрать нельзя. Измените порядок чисел.");
                return false;
            }

            board = result;
            return true;
        }

        private void StartNew(int c, int r, int[]? board)
        {
            Columns = c;
            Rows = r;

            if (Tiles.Count != c * r)
            {
                Tiles.Clear();
                for (int i = 0; i < c * r; i++)
                    Tiles.Add(new TileViewModel(i, OnTilePressed));
            }

            _board = board ?? CreateShuffled(c, r);
            _lastIndex = -1;
            Moves = 0;
            Refresh();
        }

        private void OnTilePressed(int index)
        {
            if (_board.Length == 0 || _board[index] == 0) return;

            int blank = Array.IndexOf(_board, 0);
            if (!Neighbors(blank, Columns, Rows).Contains(index)) return;

            _board[blank] = _board[index];
            _board[index] = 0;
            _lastIndex = blank;
            Moves++;
            Refresh();

            if (IsSolved(_board))
                ShowNotification("Победа!", $"Вы собрали поле за {Moves} ходов.");
        }

        private void Refresh()
        {
            int blank = Array.IndexOf(_board, 0);
            var movable = Neighbors(blank, Columns, Rows);

            for (int i = 0; i < Tiles.Count; i++)
            {
                int v = _board[i];
                var tile = Tiles[i];
                tile.Text = v == 0 ? "" : v.ToString();
                tile.Background =
                    v == 0 ? EmptyBrush :
                    i == _lastIndex ? LastBrush :
                    movable.Contains(i) ? MovableBrush :
                    NormalBrush;
            }
        }

        private static List<int> Neighbors(int idx, int c, int r)
        {
            int row = idx / c, col = idx % c;
            var list = new List<int>(4);
            if (row > 0) list.Add(idx - c);
            if (row < r - 1) list.Add(idx + c);
            if (col > 0) list.Add(idx - 1);
            if (col < c - 1) list.Add(idx + 1);
            return list;
        }

        private static bool IsSolved(int[] b)
        {
            for (int i = 0; i < b.Length - 1; i++)
                if (b[i] != i + 1) return false;
            return b[^1] == 0;
        }
        private static int[] CreateShuffled(int c, int r)
        {
            int n = c * r;
            var b = new int[n];
            for (int i = 0; i < n - 1; i++) b[i] = i + 1;
            b[n - 1] = 0;

            int blank = n - 1, prev = -1;
            do
            {
                for (int s = 0; s < n * 30; s++)
                {
                    var options = Neighbors(blank, c, r);
                    options.Remove(prev);
                    int next = options[Rng.Next(options.Count)];
                    b[blank] = b[next];
                    b[next] = 0;
                    prev = blank;
                    blank = next;
                }
            } while (IsSolved(b));

            return b;
        }
        private static bool IsSolvable(int[] b, int cols, int rows)
        {
            int inv = 0;
            for (int i = 0; i < b.Length; i++)
            {
                if (b[i] == 0) continue;
                for (int j = i + 1; j < b.Length; j++)
                    if (b[j] != 0 && b[j] < b[i]) inv++;
            }

            if (cols % 2 == 1) return inv % 2 == 0;

            int blankRowFromBottom = rows - Array.IndexOf(b, 0) / cols;
            return (inv + blankRowFromBottom) % 2 == 1;
        }
    }
}
