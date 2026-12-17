using Avalonia.Controls;
using Avalonia.Interactivity;
using System;
using System.Globalization;

namespace ychebnay_pr_kr_itog;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void Calculate_Click(object? sender, RoutedEventArgs e)
    {

        string group = GroupInput.Text ?? "";

        if (string.IsNullOrWhiteSpace(group))
        {
            ResultText.Text = "Ошибка: введите номер группы!";
            return;
        }


        if (!int.TryParse(FiveInput.Text, out int five) ||
            !int.TryParse(FourInput.Text, out int four) ||
            !int.TryParse(ThreeInput.Text, out int three) ||
            !int.TryParse(TwoInput.Text, out int two))
        {
            ResultText.Text = "Ошибка: введите целые числа!";
            return;
        }


        if (five < 0 || four < 0 || three < 0 || two < 0)
        {
            ResultText.Text = "Ошибка: оценки не могут быть отрицательными!";
            return;
        }


        int total = five + four + three + two;

        if (total == 0)
        {
            ResultText.Text = "Ошибка: количество оценок должно быть больше нуля!";
            return;
        }


        double average = (five * 5 + four * 4 + three * 3 + two * 2) / (double)total;


        double excellent = (double)(five + four) / total * 100;


        int failed = two;
        double failedPercent = (double)two / total * 100;


        if (AverageRadio.IsChecked == true)
        {
            if (RoundCheckBox.IsChecked == true)
            {
                average = Math.Round(average, 1);
            }

            ResultText.Text =
                $"Группа: {group}\n" +
                $"Средний балл группы: {average.ToString("F2", CultureInfo.CurrentCulture)}";
        }
        else if (ExcellentRadio.IsChecked == true)
        {
            ResultText.Text =
                $"Группа: {group}\n" +
                $"Доля отличников и хорошистов: {excellent:F2}%";
        }
        else if (FailedRadio.IsChecked == true)
        {
            ResultText.Text =
                $"Группа: {group}\n" +
                $"Количество неуспевающих: {failed}\n" +
                $"Доля неуспевающих: {failedPercent:F2}%";
        }
    }
}