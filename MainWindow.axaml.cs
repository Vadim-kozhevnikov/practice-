using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Interactivity;
using Avalonia.Media;
using System;
using System.Globalization;

namespace StudyPractice_Kozhevnikov;

public partial class MainWindow : Window
{
    private const double HorsePowerToKw = 0.7355;
    private const double ReserveMultiplier = 1.10;

    private bool _updatingToggles;

    public MainWindow()
    {
        InitializeComponent();
    }

    // Взаимоисключающий выбор одной из трёх операций на панели ToggleButton
    private void OperationToggle_IsCheckedChanged(object? sender, RoutedEventArgs e)
    {
        if (_updatingToggles || sender is not ToggleButton changed)
            return;

        _updatingToggles = true;
        try
        {
            if (changed.IsChecked == true)
            {
                if (changed != ToolPowerBtn) ToolPowerBtn.IsChecked = false;
                if (changed != ToolFuelBtn) ToolFuelBtn.IsChecked = false;
                if (changed != ToolEconomyBtn) ToolEconomyBtn.IsChecked = false;
            }
            else if (ToolPowerBtn.IsChecked != true
                     && ToolFuelBtn.IsChecked != true
                     && ToolEconomyBtn.IsChecked != true)
            {
                // Не допускаем состояния, когда не выбрана ни одна операция
                changed.IsChecked = true;
            }
        }
        finally
        {
            _updatingToggles = false;
        }
    }

    private void Calculate_Click(object? sender, RoutedEventArgs e)
    {
        TryPerformCalculation(out _);
    }

    private bool TryPerformCalculation(out string resultMessage)
    {
        resultMessage = string.Empty;

        string brand = (InputBrand.Text ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(brand))
        {
            ShowError("Укажите марку автомобиля.");
            return false;
        }

        if (!TryParsePositiveDouble(InputPower.Text, "Мощность двигателя (л.с.)", out double powerHp))
            return false;
        if (!TryParsePositiveDouble(InputConsumption.Text, "Расход топлива (л/100 км)", out double consumption))
            return false;
        if (!TryParsePositiveDouble(InputDistance.Text, "Длина поездки (км)", out double distance))
            return false;

        bool addReserve = ToolReserveBtn.IsChecked == true;

        if (ToolPowerBtn.IsChecked == true)
        {
            double powerKw = Math.Round(powerHp * HorsePowerToKw, 2, MidpointRounding.AwayFromZero);
            resultMessage = $"Автомобиль: {brand}\nМощность двигателя: {powerHp:F1} л.с. = {powerKw:F2} кВт";
        }
        else if (ToolFuelBtn.IsChecked == true)
        {
            double baseFuel = Math.Round(consumption * distance / 100.0, 2, MidpointRounding.AwayFromZero);
            if (addReserve)
            {
                double totalFuel = Math.Round((consumption * distance / 100.0) * ReserveMultiplier, 2, MidpointRounding.AwayFromZero);
                resultMessage =
                    $"Автомобиль: {brand}\nРасход на поездку {distance:F1} км (с запасом 10%): {totalFuel:F2} л (базовый: {baseFuel:F2} л)";
            }
            else
            {
                resultMessage = $"Автомобиль: {brand}\nРасход топлива на поездку {distance:F1} км: {baseFuel:F2} л";
            }
        }
        else
        {
            string category = EvaluateEconomy(consumption);
            if (addReserve)
            {
                double totalFuel = Math.Round((consumption * distance / 100.0) * ReserveMultiplier, 2, MidpointRounding.AwayFromZero);
                resultMessage =
                    $"Автомобиль: {brand}\nЭкономичность: {category} ({consumption:F2} л/100 км)\nНа поездку {distance:F1} км с запасом 10% потребуется: {totalFuel:F2} л";
            }
            else
            {
                resultMessage = $"Автомобиль: {brand}\nЭкономичность: {category} (расход {consumption:F2} л/100 км)";
            }
        }

        ShowSuccess(resultMessage);
        return true;
    }

    private void MenuClear_Click(object? sender, RoutedEventArgs e)
    {
        InputBrand.Text = string.Empty;
        InputPower.Text = string.Empty;
        InputConsumption.Text = string.Empty;
        InputDistance.Text = string.Empty;

        ToolPowerBtn.IsChecked = true;
        ToolReserveBtn.IsChecked = false;

        ResultText.Foreground = new SolidColorBrush(Color.Parse("#1B4F9C"));
        ResultText.Text = "Поля очищены. Введите новые параметры автомобиля.";
        ResultBorder.Background = new SolidColorBrush(Color.Parse("#FAFAFA"));
        ResultBorder.BorderBrush = new SolidColorBrush(Color.Parse("#CCCCCC"));
    }

    // Временные заглушки (будут реализованы на этапе 5)
    private void SaveAndExit_Click(object? sender, RoutedEventArgs e) => Close();
    private void MenuSettings_Click(object? sender, RoutedEventArgs e) { }
    private void MenuAbout_Click(object? sender, RoutedEventArgs e) { }

    private bool TryParsePositiveDouble(string? rawText, string fieldName, out double value)
    {
        value = 0;

        if (string.IsNullOrWhiteSpace(rawText))
        {
            ShowError($"Заполните поле «{fieldName}».");
            return false;
        }

        string normalized = rawText.Trim().Replace(',', '.');
        if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
            || !double.IsFinite(value))
        {
            ShowError($"Поле «{fieldName}» должно содержать корректное число (допустимы точка или запятая).");
            return false;
        }

        if (value <= 0)
        {
            ShowError($"Значение поля «{fieldName}» должно быть строго больше нуля.");
            return false;
        }

        return true;
    }

    private static string EvaluateEconomy(double consumptionPer100Km)
    {
        if (consumptionPer100Km <= 6.0)
            return "высокая экономичность (малый расход топлива)";
        if (consumptionPer100Km <= 9.0)
            return "средняя экономичность (умеренный расход топлива)";
        if (consumptionPer100Km <= 12.0)
            return "пониженная экономичность (повышенный расход топлива)";

        return "низкая экономичность (высокий расход топлива)";
    }

    private void ShowSuccess(string message)
    {
        ResultText.Foreground = Brushes.DarkGreen;
        ResultText.Text = message;
        ResultBorder.Background = new SolidColorBrush(Color.Parse("#F3FBF4"));
        ResultBorder.BorderBrush = new SolidColorBrush(Color.Parse("#81C784"));
    }

    private void ShowError(string message)
    {
        ResultText.Foreground = Brushes.Red;
        ResultText.Text = $"Ошибка: {message}";
        ResultBorder.Background = new SolidColorBrush(Color.Parse("#FFF5F5"));
        ResultBorder.BorderBrush = Brushes.Red;
    }
}
