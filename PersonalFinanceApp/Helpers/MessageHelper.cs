using PersonalFinanceApp.Core;

namespace PersonalFinanceApp.Helpers;

public static class MessageHelper
{
    public static bool Confirm(string message, string title = "Xác nhận")
    {
        var result = MessageBox.Show(
            message, title,
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        return result == DialogResult.Yes;
    }

    public static bool ConfirmDanger(string message, string title = "Cảnh báo")
    {
        var result = MessageBox.Show(
            message, title,
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning,
            MessageBoxDefaultButton.Button2);

        return result == DialogResult.Yes;
    }

    public static void ShowError(string message, string title = "Lỗi")
    {
        MessageBox.Show(message, title,
            MessageBoxButtons.OK,
            MessageBoxIcon.Error);
    }

    public static void ShowSuccess(string message, string title = "Thành công")
    {
        MessageBox.Show(message, title,
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    public static void ShowWarning(string message, string title = "Cảnh báo")
    {
        MessageBox.Show(message, title,
            MessageBoxButtons.OK,
            MessageBoxIcon.Warning);
    }

    public static void ShowInfo(string message, string title = "Thông tin")
    {
        MessageBox.Show(message, title,
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    public static async Task TryExecuteAsync(
        Func<Task> action,
        string errorContext = "Thao tác")
    {
        try
        {
            await action();
        }
        catch (Microsoft.Data.SqlClient.SqlException ex)
        {
            AppLogger.Error($"[{errorContext}] SqlException", ex);
            ShowError(
                $"Lỗi cơ sở dữ liệu: {ParseSqlError(ex)}",
                $"{errorContext} thất bại");
        }
        catch (ObjectDisposedException)
        {
            // Control was disposed before async operation completed — safe to ignore.
        }
        catch (InvalidOperationException ex)
        {
            AppLogger.Error($"[{errorContext}] InvalidOperationException", ex);
            ShowError(ex.Message, errorContext);
        }
        catch (Exception ex)
        {
            AppLogger.Error($"[{errorContext}] Unexpected exception", ex);
            ShowError(
                $"Đã xảy ra lỗi không mong đợi.\n{ex.Message}",
                $"{errorContext} thất bại");
        }
    }

    private static string ParseSqlError(
        Microsoft.Data.SqlClient.SqlException ex)
    {
        // Surface trigger RAISERROR messages cleanly
        if (ex.Message.Contains("Insufficient balance"))
            return "Số dư không đủ để thực hiện giao dịch này.";

        if (ex.Message.Contains("CategoryType does not match"))
            return "Danh mục không phù hợp với loại giao dịch.";

        if (ex.Message.Contains("different Currency"))
            return "Không thể chuyển khoản giữa hai tài khoản khác tiền tệ.";

        if (ex.Message.Contains("Cannot change transaction owner"))
            return "Không thể thay đổi chủ sở hữu giao dịch.";

        return ex.Message;
    }
}