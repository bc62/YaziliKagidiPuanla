using System.Windows;
using System.Windows.Threading;
using YaziliOkuyucu.Core;
using YaziliOkuyucu.Views;

namespace YaziliOkuyucu;

public partial class MainWindow : Window
{
    public static MainWindow Instance { get; private set; } = null!;
    private readonly DispatcherTimer toastTimer = new() { Interval = TimeSpan.FromSeconds(3.5) };

    public MainWindow()
    {
        InitializeComponent();
        Instance = this;
        DataPath.Text = "Veriler: " + Store.Folder;
        toastTimer.Tick += (_, _) => { Toast.Visibility = Visibility.Collapsed; toastTimer.Stop(); };
        Loaded += (_, _) => Show(new ExamsView());
        // Dosya sürükle-bırak: açık bir yazılı varsa kağıtları okur
        Drop += async (_, e) =>
        {
            if (e.Data.GetData(DataFormats.FileDrop) is string[] files && Host.Content is ExamView ev)
                await ev.ReadFiles(files);
            else if (e.Data.GetDataPresent(DataFormats.FileDrop))
                Say("Kağıtları okutmak için önce bir yazılıyı aç, sonra dosyaları bırak.");
        };
    }

    public void Show(FrameworkElement view) => Host.Content = view;

    public static void Say(string text)
    {
        var w = Instance;
        w.ToastText.Text = text;
        w.Toast.Visibility = Visibility.Visible;
        w.toastTimer.Stop(); w.toastTimer.Start();
    }

    private void OnNav(object sender, RoutedEventArgs e)
    {
        if (!IsLoaded) return;
        Show(sender == NavClasses ? new ClassesView() : new ExamsView());
    }

    public void GoExams() { NavExams.IsChecked = true; Show(new ExamsView()); }
}
