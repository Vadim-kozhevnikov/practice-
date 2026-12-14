using Avalonia.Controls;
using Avalonia.Interactivity;

namespace StudyPractice_Kozhevnikov;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Calculate_Click(object? sender, RoutedEventArgs e)
    {
        ResultText.Text = "Результат: операция будет реализована на этапе 3.";
    }
}
