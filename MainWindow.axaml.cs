using Avalonia.Controls;
using Avalonia.Media;
using System;
using System.IO;
using System.Globalization;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace ychebnay_pr_kr_itog;

public partial class MainWindow : Window, INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private string group = "";
    private string five = "";
    private string four = "";
    private string three = "";
    private string two = "";
    private string resultText = "Здесь будет отображаться результат";
    private bool roundAverage;
    private string selectedOperation = "Average";
    private string selectedColor = "LightBlue";

    private string SettingsFile => Path.Combine(AppContext.BaseDirectory, "settings.txt");

    public string Group { get => group; set { group = value; OnPropertyChanged(); CalculateResults(); } }
    public string Five { get => five; set { five = value; OnPropertyChanged(); CalculateResults(); } }
    public string Four { get => four; set { four = value; OnPropertyChanged(); CalculateResults(); } }
    public string Three { get => three; set { three = value; OnPropertyChanged(); CalculateResults(); } }
    public string Two { get => two; set { two = value; OnPropertyChanged(); CalculateResults(); } }

    public string ResultText
    {
        get => resultText;
        set { resultText = value; OnPropertyChanged(); }
    }

    public bool RoundAverage
    {
        get => roundAverage;
        set { roundAverage = value; OnPropertyChanged(); CalculateResults(); }
    }

    public ICommand AverageCommand { get; }
    public ICommand ExcellentCommand { get; }
    public ICommand FailedCommand { get; }
    public ICommand ClearCommand { get; }
    public ICommand SettingsCommand { get; }

    public MainWindow()
    {
        InitializeComponent();

        AverageCommand = new RelayCommand(() => SelectOperation("Average"));
        ExcellentCommand = new RelayCommand(() => SelectOperation("Excellent"));
        FailedCommand = new RelayCommand(() => SelectOperation("Failed"));
        SettingsCommand = new RelayCommand(async () => await OpenSettings());

        DataContext = this;

        LoadSettings(); }
        private void LoadSettings()
    {
        if (!File.Exists(SettingsFile))
            return;

        string[] settings = File.ReadAllLines(SettingsFile);

        if (settings.Length >= 2)
        {
            if (double.TryParse(settings[0], CultureInfo.InvariantCulture, out double width))
                Width = width;

            selectedColor = settings[1];

            if (selectedColor == "LightBlue" ||
                selectedColor == "LightYellow" ||
                selectedColor == "Lavender" ||
                selectedColor == "LightCyan")
            {
                MainBackground.Background = Brush.Parse(selectedColor);
            }
        }
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    private void SelectOperation(string operation)
    {
        selectedOperation = operation;
        CalculateResults();
    }

    private void CalculateResults()
    {
        if (string.IsNullOrWhiteSpace(Group))
        {
            ResultText = "Введите номер группы.";
            return;
        }

        if (!int.TryParse(string.IsNullOrWhiteSpace(Five) ? "0" : Five, out int f) ||
            !int.TryParse(string.IsNullOrWhiteSpace(Four) ? "0" : Four, out int fo) ||
            !int.TryParse(string.IsNullOrWhiteSpace(Three) ? "0" : Three, out int th) ||
            !int.TryParse(string.IsNullOrWhiteSpace(Two) ? "0" : Two, out int tw))
        {
            ResultText = "Введите целые числа в поля с оценками.";
            return;
        }

        if (f < 0 || fo < 0 || th < 0 || tw < 0)
        {
            ResultText = "Количество оценок не может быть отрицательным!";
            return;
        }

        int total = f + fo + th + tw;

        if (total == 0)
        {
            ResultText = "Количество оценок должно быть больше нуля!";
            return;
        }

        double average = (f * 5 + fo * 4 + th * 3 + tw * 2) / (double)total;
        double excellent = (double)(f + fo) / total * 100;
        double failedPercent = (double)tw / total * 100;

        if (selectedOperation == "Average")
        {
            string value = RoundAverage ? Math.Round(average, 1).ToString("F1") : average.ToString("F2");
            ResultText = $"Группа: {Group}\nСредний балл: {value}";
        }
        else if (selectedOperation == "Excellent")
        {
            ResultText = $"Группа: {Group}\nОтличники и хорошисты: {f + fo}\nДоля отличников и хорошистов: {excellent:F2}%";
        }
        else if (selectedOperation == "Failed")
        {
            ResultText = $"Группа: {Group}\nКоличество неуспевающих: {tw}\nДоля неуспевающих: {failedPercent:F2}%";
        }
    }

    private async System.Threading.Tasks.Task OpenSettings()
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

public class RelayCommand : ICommand
{
    private readonly Action execute;

    public RelayCommand(Action execute)
    {
        this.execute = execute;
    }

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => true;

    public void Execute(object? parameter)
    {
        execute();
    }

}