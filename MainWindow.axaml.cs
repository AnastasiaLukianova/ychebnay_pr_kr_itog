using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using System;
using System.IO;
using System.Globalization;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace ychebnay_pr_kr_itog;

public partial class MainWindow : Window
{
    private string selectedColor = "LightBlue";
    private string SettingsFile => Path.Combine(AppContext.BaseDirectory, "settings.txt");

    private MainWindowViewModel viewModel;

    public MainWindow()
    {
        InitializeComponent();

        viewModel = new MainWindowViewModel();
        DataContext = viewModel;

        if (File.Exists(SettingsFile))
        {
            string[] settings = File.ReadAllLines(SettingsFile);

            if (settings.Length >= 2)
            {
                if (double.TryParse(settings[0], CultureInfo.InvariantCulture, out double width))
                    Width = width;

                selectedColor = settings[1];
                MainBackground.Background = Brush.Parse(selectedColor);
            }
        }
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
                Width.ToString(CultureInfo.InvariantCulture),
                selectedColor
            });
        }
    }
}

public class MainWindowViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private string group = "";
    private string five = "";
    private string four = "";
    private string three = "";
    private string two = "";
    private bool roundAverage;
    private string resultText = "Введите данные для расчёта.";

    public string Group
    {
        get => group;
        set { group = value; OnPropertyChanged(); Calculate(); }
    }

    public string Five
    {
        get => five;
        set { five = value; OnPropertyChanged(); Calculate(); }
    }

    public string Four
    {
        get => four;
        set { four = value; OnPropertyChanged(); Calculate(); }
    }

    public string Three
    {
        get => three;
        set { three = value; OnPropertyChanged(); Calculate(); }
    }

    public string Two
    {
        get => two;
        set { two = value; OnPropertyChanged(); Calculate(); }
    }

    public bool RoundAverage
    {
        get => roundAverage;
        set { roundAverage = value; OnPropertyChanged(); Calculate(); }
    }

    public string ResultText
    {
        get => resultText;
        set { resultText = value; OnPropertyChanged(); }
    }

    public ICommand ClearCommand { get; }

    public MainWindowViewModel()
    {
        ClearCommand = new RelayCommand(Clear);
    }

    private void Calculate()
    {
        if (string.IsNullOrWhiteSpace(Group))
        {
            ResultText = "Введите номер группы.";
            return;
        }

        if (!int.TryParse(Five == "" ? "0" : Five, out int f) ||
            !int.TryParse(Four == "" ? "0" : Four, out int fo) ||
            !int.TryParse(Three == "" ? "0" : Three, out int t) ||
            !int.TryParse(Two == "" ? "0" : Two, out int tw))
        {
            ResultText = "Введите целые числа.";
            return;
        }

        if (f < 0 || fo < 0 || t < 0 || tw < 0)
        {
            ResultText = "Количество оценок не может быть отрицательным.";
            return;
        }

        int total = f + fo + t + tw;

        if (total == 0)
        {
            ResultText = "Количество оценок должно быть больше нуля.";
            return;
        }
        double average = (f * 5 + fo * 4 + t * 3 + tw * 2) / (double)total;
        double excellent = (double)(f + fo) / total * 100;
        double failedPercent = (double)tw / total * 100;

        string averageText = RoundAverage
            ? Math.Round(average, 1).ToString("F1")
            : average.ToString("F2");

        ResultText =
            $"Группа: {Group}\n\n" +
            $"Средний балл: {averageText}\n\n" +
            $"Отличники и хорошисты: {f + fo}\n" +
            $"Доля отличников и хорошистов: {excellent:F2}%\n\n" +
            $"Неуспевающие: {tw}\n" +
            $"Доля неуспевающих: {failedPercent:F2}%\n\n" ;
    }

    private void Clear()
    {
        Group = "";
        Five = "";
        Four = "";
        Three = "";
        Two = "";
        RoundAverage = false;
        ResultText = "Введите данные для расчёта.";
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}

public class RelayCommand : ICommand
{
    private readonly Action execute;

    public event EventHandler? CanExecuteChanged;

    public RelayCommand(Action execute)
    {
        this.execute = execute;
    }

    public bool CanExecute(object? parameter) => true;

    public void Execute(object? parameter)
    {
        execute();
    }
}