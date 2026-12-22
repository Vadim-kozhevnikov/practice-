using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System;
using System.IO;
using System.Text;

namespace StudyPractice_Kozhevnikov;

public partial class MainWindow : Window
{
    private const string SettingsFilePath = "settings.txt";
    private const string ResultsFilePath = "results.txt";

    private readonly MainViewModel _viewModel = new();
    private int _currentWidth = 620;
    private string _currentBgColor = "White";

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _viewModel;
        LoadSettingsFromFile();
    }

    private void ToggleCalcMenu_Click(object? sender, RoutedEventArgs e)
    {
        _viewModel.IsCalcMenuOpen = !_viewModel.IsCalcMenuOpen;
    }

    private void ToggleSettingsMenu_Click(object? sender, RoutedEventArgs e)
    {
        _viewModel.IsSettingsMenuOpen = !_viewModel.IsSettingsMenuOpen;
    }

    private void SelectPower_Click(object? sender, RoutedEventArgs e) => _viewModel.SelectMode("Power");
    private void SelectFuel_Click(object? sender, RoutedEventArgs e) => _viewModel.SelectMode("Fuel");
    private void SelectEconomy_Click(object? sender, RoutedEventArgs e) => _viewModel.SelectMode("Economy");
    private void ToggleReserve_Click(object? sender, RoutedEventArgs e) => _viewModel.ToggleReserve();
    private void ToggleToolBar_Click(object? sender, RoutedEventArgs e) => _viewModel.ToggleToolBar();

    // Сохранение текущего расчёта в results.txt и выход из программы
    private void SaveAndExit_Click(object? sender, RoutedEventArgs e)
    {
        _viewModel.CloseMenus();

        if (!_viewModel.IsAllEmpty())
        {
            _viewModel.Recalculate();
            if (!_viewModel.HasValidResult)
                return;

            try
            {
                using var writer = new StreamWriter(ResultsFilePath, append: true, Encoding.UTF8);
                writer.WriteLine(DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss"));
                writer.WriteLine(_viewModel.ResultText);
                writer.WriteLine();
            }
            catch (Exception ex)
            {
                _viewModel.SetError($"Ошибка записи в results.txt: {ex.Message}");
                return;
            }
        }

        Close();
    }

    // Модальный вызов окна настроек с передачей текущих параметров окна
    private async void MenuSettings_Click(object? sender, RoutedEventArgs e)
    {
        _viewModel.CloseMenus();

        var settingsWindow = new SettingsWindow(_currentWidth, _currentBgColor);
        await settingsWindow.ShowDialog(this);

        if (settingsWindow.IsApplied)
        {
            ApplyWindowSettings(settingsWindow.SelectedWidth, settingsWindow.SelectedBgColor);
            SaveSettingsToFile(_currentWidth, _currentBgColor);
        }
    }

    private void ApplyWindowSettings(int width, string colorName)
    {
        if (width < 540 || width > 1200)
            width = 620;

        _currentWidth = width;
        Width = width;

        switch (colorName)
        {
            case "LightGray":
                _currentBgColor = "LightGray";
                Background = Brushes.LightGray;
                break;
            case "LightBlue":
                _currentBgColor = "LightBlue";
                Background = new SolidColorBrush(Color.Parse("#DCEEFB"));
                break;
            default:
                _currentBgColor = "White";
                Background = Brushes.White;
                break;
        }
    }

    private void SaveSettingsToFile(int width, string colorName)
    {
        try
        {
            using var writer = new StreamWriter(SettingsFilePath, append: false, Encoding.UTF8);
            writer.WriteLine($"{width};{colorName}");
        }
        catch (Exception ex)
        {
            _viewModel.SetError($"Ошибка сохранения настроек: {ex.Message}");
        }
    }

    private void LoadSettingsFromFile()
    {
        if (!File.Exists(SettingsFilePath))
            return;

        try
        {
            using var reader = new StreamReader(SettingsFilePath, Encoding.UTF8);
            string? line = reader.ReadLine();
            if (string.IsNullOrWhiteSpace(line))
                return;

            string[] parts = line.Split(';');
            if (parts.Length == 2 && int.TryParse(parts[0].Trim(), out int width))
            {
                ApplyWindowSettings(width, parts[1].Trim());
            }
        }
        catch
        {
            // При повреждённом файле оставляем параметры по умолчанию
        }
    }
}
