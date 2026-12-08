using System;
using System.Collections.ObjectModel;
using System.IO;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.Data.Sqlite;

namespace AndroidApp.Views;

public partial class DatabasePage : UserControl
{
    private readonly ObservableCollection<DatabaseItem> _records = new();
    private readonly string _connectionString;
    private DatabaseItem? _selectedItem;

    public DatabasePage()
    {
        InitializeComponent();

        var folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        Directory.CreateDirectory(folder);

        var databasePath = Path.Combine(folder, "MyDatabase.db");
        _connectionString = $"Data Source={databasePath}";

        RecordsListBox.ItemsSource = _records;

        try
        {
            CreateDatabase();
            LoadRecords();
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Ошибка открытия БД: {ex.Message}";
        }
    }

    private void CreateDatabase()
    {
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = @"
            CREATE TABLE IF NOT EXISTS MyTable (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                name TEXT NOT NULL
            );";
        command.ExecuteNonQuery();
    }

    private void AddButton_Click(object? sender, RoutedEventArgs e)
    {
        var name = NameTextBox.Text?.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            StatusText.Text = "Введите имя записи.";
            return;
        }

        try
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "INSERT INTO MyTable (name) VALUES ($name);";
            command.Parameters.AddWithValue("$name", name);
            command.ExecuteNonQuery();

            NameTextBox.Text = string.Empty;
            LoadRecords();
            StatusText.Text = "Запись добавлена.";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Ошибка добавления: {ex.Message}";
        }
    }

    private void UpdateButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_selectedItem == null)
        {
            StatusText.Text = "Сначала выберите запись.";
            return;
        }

        var name = NameTextBox.Text?.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            StatusText.Text = "Введите новое имя.";
            return;
        }

        try
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "UPDATE MyTable SET name = $name WHERE id = $id;";
            command.Parameters.AddWithValue("$name", name);
            command.Parameters.AddWithValue("$id", _selectedItem.Id);
            command.ExecuteNonQuery();

            NameTextBox.Text = string.Empty;
            _selectedItem = null;
            RecordsListBox.SelectedItem = null;
            LoadRecords();
            StatusText.Text = "Запись изменена.";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Ошибка изменения: {ex.Message}";
        }
    }

    private void DeleteButton_Click(object? sender, RoutedEventArgs e)
    {
        if (_selectedItem == null)
        {
            StatusText.Text = "Сначала выберите запись.";
            return;
        }

        try
        {
            using var connection = new SqliteConnection(_connectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "DELETE FROM MyTable WHERE id = $id;";
            command.Parameters.AddWithValue("$id", _selectedItem.Id);
            command.ExecuteNonQuery();

            NameTextBox.Text = string.Empty;
            _selectedItem = null;
            RecordsListBox.SelectedItem = null;
            LoadRecords();
            StatusText.Text = "Запись удалена.";
        }
        catch (Exception ex)
        {
            StatusText.Text = $"Ошибка удаления: {ex.Message}";
        }
    }

    private void ShowButton_Click(object? sender, RoutedEventArgs e)
    {
        LoadRecords();
    }

    private void LoadRecords()
    {
        _records.Clear();

        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        var sortColumn = SortFieldCombo.SelectedIndex == 1 ? "name COLLATE NOCASE" : "id";
        var sortDirection = DescendingCheckBox.IsChecked == true ? "DESC" : "ASC";

        using var command = connection.CreateCommand();
        command.CommandText = $"SELECT id, name FROM MyTable ORDER BY {sortColumn} {sortDirection};";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            _records.Add(new DatabaseItem
            {
                Id = reader.GetInt64(0),
                Name = reader.GetString(1)
            });
        }

        StatusText.Text = $"Записей в базе: {_records.Count}.";
    }

    private void RecordsListBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        _selectedItem = RecordsListBox.SelectedItem as DatabaseItem;
        if (_selectedItem != null)
            NameTextBox.Text = _selectedItem.Name;
    }

}

public class DatabaseItem
{
        public long Id { get; set; }
        public string Name { get; set; } = string.Empty;
    public string DisplayText => $"{Name} (ID: {Id})";
}
