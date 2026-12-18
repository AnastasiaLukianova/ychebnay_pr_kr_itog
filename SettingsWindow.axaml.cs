using Avalonia.Controls;
using Avalonia.Interactivity;

namespace ychebnay_pr_kr_itog;

public partial class SettingsWindow : Window
{
    public SettingsWindow(double currentWidth, string currentColor)
    {
        InitializeComponent();

        Width800.IsChecked = currentWidth == 800;
        Width900.IsChecked = currentWidth == 900;
        Width1000.IsChecked = currentWidth == 1000;

        BlueColor.IsChecked = currentColor == "LightBlue";
        YellowColor.IsChecked = currentColor == "LightYellow";
        LavenderColor.IsChecked = currentColor == "Lavender";
        CyanColor.IsChecked = currentColor == "LightCyan";
    }

    private void Apply_Click(object? sender, RoutedEventArgs e)
    {
        double selectedWidth = 800;
        string selectedColor = "LightBlue";

        if (Width900.IsChecked == true) selectedWidth = 900;
        if (Width1000.IsChecked == true) selectedWidth = 1000;

        if (YellowColor.IsChecked == true) selectedColor = "LightYellow";
        if (LavenderColor.IsChecked == true) selectedColor = "Lavender";
        if (CyanColor.IsChecked == true) selectedColor = "LightCyan";

        Close(new AppSettings
        {
            Width = selectedWidth,
            BackgroundColor = selectedColor
        });
    }

    private void Cancel_Click(object? sender, RoutedEventArgs e)
    {
        Close(null);
    }
}

public class AppSettings
{
    public double Width { get; set; }
    public string BackgroundColor { get; set; } = "LightBlue";
}