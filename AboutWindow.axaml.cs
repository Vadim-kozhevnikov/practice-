using Avalonia.Controls;
using Avalonia.Interactivity;

namespace StudyPractice_Kozhevnikov;

public partial class AboutWindow : Window
{
    public AboutWindow()
    {
        InitializeComponent();
    }

    private void Close_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}
