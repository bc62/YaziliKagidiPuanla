using System.Windows;
using System.Windows.Threading;
using YaziliOkuyucu.Core;
using YaziliOkuyucu.Omr;

namespace YaziliOkuyucu;

public partial class App : Application
{
    public static Store Store { get; } = Store.Load();

    private static SheetReader? reader;
    /// <summary>İlk kullanımda yüklenir (OpenCV ve rakam modeli).</summary>
    public static SheetReader Reader => reader ??= new SheetReader(new DigitClassifier());

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException += OnError;
    }

    private void OnError(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        MessageBox.Show("Beklenmeyen bir hata oluştu:\n\n" + e.Exception.Message, "Yazılı Okuyucu", MessageBoxButton.OK, MessageBoxImage.Warning);
        e.Handled = true;
    }
}
