using Avalonia.Controls;
using Avalonia.Interactivity;

namespace ychebnay_pr_kr_itog;

public partial class MainWindow : Window
{
    public MainWindow() { InitializeComponent(); }

    private void Calculate_Click(object? sender, RoutedEventArgs e)
    {
        if (AverageRadio.IsChecked == true)
        {
            ResultText.Text = "Выбран расчёт среднего балла группы.";
            if (RoundCheckBox.IsChecked == true) ResultText.Text += "\nСредний балл будет округлён до 1 знака.";
        }
        else if (ExcellentRadio.IsChecked == true)
        {
            ResultText.Text = "Выбран расчёт доли отличников и хорошистов.";
        }
        else if (FailedRadio.IsChecked == true)
        {
            ResultText.Text = "Выбран расчёт количества и доли неуспевающих.";
        }
    }

}