using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System;
using System.IO;
using System.Globalization;

namespace ychebnay_pr_kr_itog;

public partial class MainWindow : Window
{
    private string selectedOperation = "Average";
    private string selectedColor = "LightBlue";
    private string SettingsFile => Path.Combine(AppContext.BaseDirectory, "settings.txt");

    public MainWindow()
    {
        InitializeComponent();

        if (File.Exists(SettingsFile))
        {
            string[] settings = File.ReadAllLines(SettingsFile);

            if (settings.Length >= 2)
            {
                if (double.TryParse(settings[0], System.Globalization.CultureInfo.InvariantCulture, out double width))
                    Width = width;

                selectedColor = settings[1];
                MainBackground.Background = Brush.Parse(selectedColor);
            }
        }
    }
    private void Calculate_Click(object? sender, RoutedEventArgs e)
    {
        string group = GroupInput.Text ?? "";

        if (string.IsNullOrWhiteSpace(group))
        {
            ResultText.Text = "Ошибка: введите номер группы!";
            return;
        }

        if (!int.TryParse(FiveInput.Text, out int five) || !int.TryParse(FourInput.Text, out int four) || !int.TryParse(ThreeInput.Text, out int three) || !int.TryParse(TwoInput.Text, out int two))
        {
            ResultText.Text = "Ошибка: введите целые числа!";
            return;
        }

        if (five < 0 || four < 0 || three < 0 || two < 0)
        {
            ResultText.Text = "Ошибка: количество оценок не может быть отрицательным!";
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
        double failedPercent = (double)two / total * 100;

        if (selectedOperation == "Average")
        {
            if (RoundCheckBox.IsChecked == true)
                ResultText.Text = $"Группа: {group}\nСредний балл: {Math.Round(average, 1):F1}";
            else
                ResultText.Text = $"Группа: {group}\nСредний балл: {average:F2}";
        }
        else if (selectedOperation == "Excellent")
        {
            ResultText.Text = $"Группа: {group}\nДоля отличников и хорошистов: {excellent:F2}%";
        }
        else if (selectedOperation == "Failed")
        {
            ResultText.Text = $"Группа: {group}\nКоличество неуспевающих: {two}\nДоля неуспевающих: {failedPercent:F2}%";
        }
    }

    private void Average_Click(object? sender, RoutedEventArgs e)
    {
        selectedOperation = "Average";
        Calculate_Click(sender, e);
    }

    private void Excellent_Click(object? sender, RoutedEventArgs e)
    {
        selectedOperation = "Excellent";
        Calculate_Click(sender, e);
    }

    private void Failed_Click(object? sender, RoutedEventArgs e)
    {
        selectedOperation = "Failed";
        Calculate_Click(sender, e);
    }

    private void Clear_Click(object? sender, RoutedEventArgs e)
    {
        GroupInput.Text = "";
        FiveInput.Text = "";
        FourInput.Text = "";
        ThreeInput.Text = "";
        TwoInput.Text = "";
        RoundCheckBox.IsChecked = false;
        selectedOperation = "Average";
        ResultText.Text = "Здесь будет отображаться результат";
    }
    private async void Settings_Click(object? sender, RoutedEventArgs e)
    {
        SettingsWindow settings = new SettingsWindow(Width, selectedColor);
        AppSettings? result = await settings.ShowDialog<AppSettings?>(this);

        if (result != null)
        {
            Width = result.Width;
            selectedColor = result.BackgroundColor;
            MainBackground.Background = Brush.Parse(selectedColor);

            File.WriteAllLines(SettingsFile, new[]
            {
            Width.ToString(System.Globalization.CultureInfo.InvariantCulture),
            selectedColor
        });

        }
    }

    private void SaveSettings()
    {
        File.WriteAllText(SettingsFile, Width.ToString(CultureInfo.InvariantCulture));
    }
}