using System.Windows.Forms;
using PersonalFinanceApp.Core;
using PersonalFinanceApp.UI.Forms;

namespace PersonalFinanceApp;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        Application.ThreadException += OnUiThreadException;
        AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);

        ApplicationConfiguration.Initialize();
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);

        AppLogger.Info("Application starting");

        if (!DatabaseConnection.CanConnect())
        {
            AppLogger.Error("Startup DB check failed — SQL Server unreachable");
            MessageBox.Show(
                "Không thể kết nối đến cơ sở dữ liệu.\n\n" +
                "Vui lòng kiểm tra SQL Server đang chạy và thử lại.",
                "Lỗi kết nối",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        Application.Run(new AuthForm());
        AppLogger.Info("Application exiting normally");
    }

    private static void OnUiThreadException(object sender, ThreadExceptionEventArgs e)
    {
        AppLogger.Error("Unhandled UI thread exception", e.Exception);
        MessageBox.Show(
            $"Đã xảy ra lỗi không mong đợi.\n\n{e.Exception.Message}\n\n" +
            "Chi tiết đã được ghi vào file log.",
            "Lỗi ứng dụng",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }

    private static void OnUnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception ex)
            AppLogger.Error("Unhandled non-UI exception", ex);
        else
            AppLogger.Error($"Unhandled non-UI exception (non-Exception): {e.ExceptionObject}");
    }
}