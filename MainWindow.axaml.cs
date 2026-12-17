using Avalonia.Controls;
using Avalonia.Interactivity;

namespace ychebnay_pr_kr_itog;

public partial class MainWindow : Window
{
    public MainWindow() { InitializeComponent(); }

    private void Calculate_Click(object? sender, RoutedEventArgs e)
    {
        ResultText.Text = "Здесь будет результат";
    }

}