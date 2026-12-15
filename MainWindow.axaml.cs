using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System;
using System.Globalization;

namespace StudyPractice_Kozhevnikov;

public partial class MainWindow : Window
{
    private const double HorsePowerToKw = 0.7355;
    private const double ReserveMultiplier = 1.10;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void Calculate_Click(object? sender, RoutedEventArgs e)
    {
        string brand = (InputBrand.Text ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(brand))
        {
            ShowError("Укажите марку автомобиля.");
            return;
        }

        if (!TryParsePositiveDouble(InputPower.Text, "Мощность двигателя (л.с.)", out double powerHp))
            return;
        if (!TryParsePositiveDouble(InputConsumption.Text, "Расход топлива (л/100 км)", out double consumption))
            return;
        if (!TryParsePositiveDouble(InputDistance.Text, "Длина поездки (км)", out double distance))
            return;

        bool addReserve = CheckReserve.IsChecked == true;
        string resultMessage;

        if (RadioPowerKw.IsChecked == true)
        {
            double powerKw = Math.Round(powerHp * HorsePowerToKw, 2, MidpointRounding.AwayFromZero);
            resultMessage = $"Автомобиль: {brand}\nМощность двигателя: {powerHp:F1} л.с. = {powerKw:F2} кВт";
        }
        else if (RadioTripFuel.IsChecked == true)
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
    }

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
