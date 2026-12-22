using Avalonia.Media;
using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace StudyPractice_Kozhevnikov;

public class MainViewModel : INotifyPropertyChanged
{
    private const double HorsePowerToKw = 0.7355;
    private const double ReserveMultiplier = 1.10;

    private static readonly IBrush ActiveBg = new SolidColorBrush(Color.Parse("#0078D4"));
    private static readonly IBrush InactiveBg = new SolidColorBrush(Color.Parse("#D0D0D0"));
    private static readonly IBrush MenuOpenBg = new SolidColorBrush(Color.Parse("#D6E6F5"));

    private string _brand = string.Empty;
    private string _powerText = string.Empty;
    private string _consumptionText = string.Empty;
    private string _distanceText = string.Empty;

    private bool _isPowerMode = true;
    private bool _isFuelMode;
    private bool _isEconomyMode;
    private bool _addReserve;
    private bool _isToolBarVisible = true;
    private bool _isCalcMenuOpen;
    private bool _isSettingsMenuOpen;

    private string _resultText = "Введите параметры автомобиля для автоматического расчёта.";
    private IBrush _resultColor = new SolidColorBrush(Color.Parse("#1B4F9C"));
    private IBrush _resultBackground = new SolidColorBrush(Color.Parse("#FAFAFA"));
    private IBrush _resultBorder = new SolidColorBrush(Color.Parse("#CCCCCC"));

    public event PropertyChangedEventHandler? PropertyChanged;

    public bool HasValidResult { get; private set; }

    public string Brand
    {
        get => _brand;
        set { _brand = value ?? string.Empty; OnPropertyChanged(); Recalculate(); }
    }

    public string PowerText
    {
        get => _powerText;
        set { _powerText = value ?? string.Empty; OnPropertyChanged(); Recalculate(); }
    }

    public string ConsumptionText
    {
        get => _consumptionText;
        set { _consumptionText = value ?? string.Empty; OnPropertyChanged(); Recalculate(); }
    }

    public string DistanceText
    {
        get => _distanceText;
        set { _distanceText = value ?? string.Empty; OnPropertyChanged(); Recalculate(); }
    }

    public bool IsPowerMode => _isPowerMode;
    public bool IsFuelMode => _isFuelMode;
    public bool IsEconomyMode => _isEconomyMode;
    public bool AddReserve => _addReserve;

    public bool IsToolBarVisible
    {
        get => _isToolBarVisible;
        set
        {
            _isToolBarVisible = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(MenuToolBarLabel));
        }
    }

    public bool IsCalcMenuOpen
    {
        get => _isCalcMenuOpen;
        set
        {
            _isCalcMenuOpen = value;
            if (value) _isSettingsMenuOpen = false;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsSettingsMenuOpen));
            OnPropertyChanged(nameof(CalcMenuBtnBg));
            OnPropertyChanged(nameof(SettingsMenuBtnBg));
        }
    }

    public bool IsSettingsMenuOpen
    {
        get => _isSettingsMenuOpen;
        set
        {
            _isSettingsMenuOpen = value;
            if (value) _isCalcMenuOpen = false;
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsCalcMenuOpen));
            OnPropertyChanged(nameof(CalcMenuBtnBg));
            OnPropertyChanged(nameof(SettingsMenuBtnBg));
        }
    }

    // Цвета и подписи кнопок меню и панели инструментов (синхронизация через привязки)
    public IBrush CalcMenuBtnBg => _isCalcMenuOpen ? MenuOpenBg : Brushes.Transparent;
    public IBrush SettingsMenuBtnBg => _isSettingsMenuOpen ? MenuOpenBg : Brushes.Transparent;

    public IBrush PowerBtnBg => _isPowerMode ? ActiveBg : InactiveBg;
    public IBrush PowerBtnFg => _isPowerMode ? Brushes.White : Brushes.Black;
    public IBrush FuelBtnBg => _isFuelMode ? ActiveBg : InactiveBg;
    public IBrush FuelBtnFg => _isFuelMode ? Brushes.White : Brushes.Black;
    public IBrush EconomyBtnBg => _isEconomyMode ? ActiveBg : InactiveBg;
    public IBrush EconomyBtnFg => _isEconomyMode ? Brushes.White : Brushes.Black;
    public IBrush ReserveBtnBg => _addReserve ? ActiveBg : InactiveBg;
    public IBrush ReserveBtnFg => _addReserve ? Brushes.White : Brushes.Black;

    public string MenuPowerLabel => (_isPowerMode ? "✓  " : "     ") + "Перевести мощность в кВт";
    public string MenuFuelLabel => (_isFuelMode ? "✓  " : "     ") + "Расход топлива на поездку (л)";
    public string MenuEconomyLabel => (_isEconomyMode ? "✓  " : "     ") + "Оценить экономичность";
    public string MenuReserveLabel => (_addReserve ? "✓  " : "     ") + "Добавить 10% запаса топлива";
    public string MenuToolBarLabel => (_isToolBarVisible ? "✓  " : "     ") + "Показать панель инструментов";

    public string ResultText
    {
        get => _resultText;
        private set { _resultText = value; OnPropertyChanged(); }
    }

    public IBrush ResultColor
    {
        get => _resultColor;
        private set { _resultColor = value; OnPropertyChanged(); }
    }

    public IBrush ResultBackground
    {
        get => _resultBackground;
        private set { _resultBackground = value; OnPropertyChanged(); }
    }

    public IBrush ResultBorder
    {
        get => _resultBorder;
        private set { _resultBorder = value; OnPropertyChanged(); }
    }

    public void SelectMode(string mode)
    {
        _isPowerMode = mode == "Power";
        _isFuelMode = mode == "Fuel";
        _isEconomyMode = mode == "Economy";
        CloseMenus();
        NotifyButtonsChanged();
        Recalculate();
    }

    public void ToggleReserve()
    {
        _addReserve = !_addReserve;
        CloseMenus();
        OnPropertyChanged(nameof(AddReserve));
        OnPropertyChanged(nameof(ReserveBtnBg));
        OnPropertyChanged(nameof(ReserveBtnFg));
        OnPropertyChanged(nameof(MenuReserveLabel));
        Recalculate();
    }

    public void ToggleToolBar()
    {
        IsToolBarVisible = !IsToolBarVisible;
        CloseMenus();
    }

    public void CloseMenus()
    {
        if (!_isCalcMenuOpen && !_isSettingsMenuOpen)
            return;

        _isCalcMenuOpen = false;
        _isSettingsMenuOpen = false;
        OnPropertyChanged(nameof(IsCalcMenuOpen));
        OnPropertyChanged(nameof(IsSettingsMenuOpen));
        OnPropertyChanged(nameof(CalcMenuBtnBg));
        OnPropertyChanged(nameof(SettingsMenuBtnBg));
    }

    public bool IsAllEmpty()
    {
        return string.IsNullOrWhiteSpace(Brand)
            && string.IsNullOrWhiteSpace(PowerText)
            && string.IsNullOrWhiteSpace(ConsumptionText)
            && string.IsNullOrWhiteSpace(DistanceText);
    }

    // Автоматический пересчёт при любом изменении ввода или выбранной операции
    public void Recalculate()
    {
        if (IsAllEmpty())
        {
            HasValidResult = false;
            ResultColor = new SolidColorBrush(Color.Parse("#1B4F9C"));
            ResultBackground = new SolidColorBrush(Color.Parse("#FAFAFA"));
            ResultBorder = new SolidColorBrush(Color.Parse("#CCCCCC"));
            ResultText = "Введите параметры автомобиля для автоматического расчёта.";
            return;
        }

        string brand = Brand.Trim();
        if (string.IsNullOrWhiteSpace(brand))
        {
            SetError("Укажите марку автомобиля.");
            return;
        }

        if (!TryParsePositive(PowerText, "Мощность двигателя (л.с.)", out double powerHp))
            return;
        if (!TryParsePositive(ConsumptionText, "Расход топлива (л/100 км)", out double consumption))
            return;
        if (!TryParsePositive(DistanceText, "Длина поездки (км)", out double distance))
            return;

        string message;
        if (_isPowerMode)
        {
            double powerKw = Math.Round(powerHp * HorsePowerToKw, 2, MidpointRounding.AwayFromZero);
            message = $"Автомобиль: {brand}\nМощность двигателя: {powerHp:F1} л.с. = {powerKw:F2} кВт";
        }
        else if (_isFuelMode)
        {
            double baseFuel = Math.Round(consumption * distance / 100.0, 2, MidpointRounding.AwayFromZero);
            if (_addReserve)
            {
                double totalFuel = Math.Round((consumption * distance / 100.0) * ReserveMultiplier, 2, MidpointRounding.AwayFromZero);
                message = $"Автомобиль: {brand}\nРасход на поездку {distance:F1} км (с запасом 10%): {totalFuel:F2} л (базовый: {baseFuel:F2} л)";
            }
            else
            {
                message = $"Автомобиль: {brand}\nРасход топлива на поездку {distance:F1} км: {baseFuel:F2} л";
            }
        }
        else
        {
            string category = EvaluateEconomy(consumption);
            if (_addReserve)
            {
                double totalFuel = Math.Round((consumption * distance / 100.0) * ReserveMultiplier, 2, MidpointRounding.AwayFromZero);
                message = $"Автомобиль: {brand}\nЭкономичность: {category} ({consumption:F2} л/100 км)\nНа поездку {distance:F1} км с запасом 10% потребуется: {totalFuel:F2} л";
            }
            else
            {
                message = $"Автомобиль: {brand}\nЭкономичность: {category} (расход {consumption:F2} л/100 км)";
            }
        }

        HasValidResult = true;
        ResultColor = Brushes.DarkGreen;
        ResultBackground = new SolidColorBrush(Color.Parse("#F3FBF4"));
        ResultBorder = new SolidColorBrush(Color.Parse("#81C784"));
        ResultText = message;
    }

    private bool TryParsePositive(string rawText, string fieldName, out double value)
    {
        value = 0;

        if (string.IsNullOrWhiteSpace(rawText))
        {
            SetError($"Заполните поле «{fieldName}».");
            return false;
        }

        string normalized = rawText.Trim().Replace(',', '.');
        if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out value)
            || !double.IsFinite(value))
        {
            SetError($"Поле «{fieldName}» должно содержать корректное число (допустимы точка или запятая).");
            return false;
        }

        if (value <= 0)
        {
            SetError($"Значение поля «{fieldName}» должно быть строго больше нуля.");
            return false;
        }

        return true;
    }

    private static string EvaluateEconomy(double consumption)
    {
        if (consumption <= 6.0)
            return "высокая экономичность (малый расход топлива)";
        if (consumption <= 9.0)
            return "средняя экономичность (умеренный расход топлива)";
        if (consumption <= 12.0)
            return "пониженная экономичность (повышенный расход топлива)";

        return "низкая экономичность (высокий расход топлива)";
    }

    public void SetError(string message)
    {
        HasValidResult = false;
        ResultColor = Brushes.Red;
        ResultBackground = new SolidColorBrush(Color.Parse("#FFF5F5"));
        ResultBorder = Brushes.Red;
        ResultText = $"Ошибка: {message}";
    }

    private void NotifyButtonsChanged()
    {
        OnPropertyChanged(nameof(IsPowerMode));
        OnPropertyChanged(nameof(IsFuelMode));
        OnPropertyChanged(nameof(IsEconomyMode));
        OnPropertyChanged(nameof(PowerBtnBg));
        OnPropertyChanged(nameof(PowerBtnFg));
        OnPropertyChanged(nameof(FuelBtnBg));
        OnPropertyChanged(nameof(FuelBtnFg));
        OnPropertyChanged(nameof(EconomyBtnBg));
        OnPropertyChanged(nameof(EconomyBtnFg));
        OnPropertyChanged(nameof(MenuPowerLabel));
        OnPropertyChanged(nameof(MenuFuelLabel));
        OnPropertyChanged(nameof(MenuEconomyLabel));
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
