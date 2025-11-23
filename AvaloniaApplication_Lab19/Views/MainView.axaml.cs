using Avalonia.Controls;
using System.Diagnostics;

namespace AvaloniaApplication_Lab19.Views;

public partial class MainView : UserControl
{
    public MainView()
    {
        InitializeComponent();
    }

    private void Button_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {

        if (double.TryParse(Celsius.Text, out double C))
        {
            var F = C * (9d / 5d) + 32;
            Fahrenheit.Text = F.ToString("0.0");

            Debug.WriteLine($"Converted: {C}°C = {F}°F");
        }
        else
        {
            Celsius.Text = "0";
            Fahrenheit.Text = "0";
            Debug.WriteLine("Invalid input, reset to 0");
        }
    }
}
