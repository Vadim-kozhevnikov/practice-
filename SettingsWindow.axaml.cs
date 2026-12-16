using Avalonia.Controls;
using Avalonia.Interactivity;

namespace StudyPractice_Kozhevnikov;

public partial class SettingsWindow : Window
{
    public int SelectedWidth { get; private set; } = 620;
    public string SelectedBgColor { get; private set; } = "White";
    public bool IsApplied { get; private set; }

    public SettingsWindow()
    {
        InitializeComponent();
    }

    // Конструктор с передачей текущих параметров главного окна
    public SettingsWindow(int currentWidth, string currentBgColor) : this()
    {
        SelectedWidth = currentWidth;
        SelectedBgColor = currentBgColor;

        if (currentWidth <= 580)
            RadioWidthCompact.IsChecked = true;
        else if (currentWidth >= 760)
            RadioWidthWide.IsChecked = true;
        else
            RadioWidthNormal.IsChecked = true;

        if (currentBgColor == "LightGray")
            RadioColorLightGray.IsChecked = true;
        else if (currentBgColor == "LightBlue")
            RadioColorLightBlue.IsChecked = true;
        else
            RadioColorWhite.IsChecked = true;
    }

    private void Apply_Click(object? sender, RoutedEventArgs e)
    {
        if (RadioWidthCompact.IsChecked == true)
            SelectedWidth = 560;
        else if (RadioWidthWide.IsChecked == true)
            SelectedWidth = 800;
        else
            SelectedWidth = 620;

        if (RadioColorLightGray.IsChecked == true)
            SelectedBgColor = "LightGray";
        else if (RadioColorLightBlue.IsChecked == true)
            SelectedBgColor = "LightBlue";
        else
            SelectedBgColor = "White";

        IsApplied = true;
        Close();
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e)
    {
        IsApplied = false;
        Close();
    }
}
