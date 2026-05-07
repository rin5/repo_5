namespace PersonalFinanceApp.Helpers;

public static class PasswordHelper
{
    private const int WorkFactor = 12;

    public static string HashPassword(string plainText)
    {
        if (string.IsNullOrWhiteSpace(plainText))
            throw new ArgumentException("Password cannot be empty.", nameof(plainText));

        return BCrypt.Net.BCrypt.HashPassword(plainText, WorkFactor);
    }

    public static bool VerifyPassword(string plainText, string hash)
    {
        if (string.IsNullOrWhiteSpace(plainText) || string.IsNullOrWhiteSpace(hash))
            return false;

        return BCrypt.Net.BCrypt.Verify(plainText, hash);
    }

    public static (bool Valid, string Message) ValidateStrength(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return (false, "Mật khẩu không được để trống.");

        if (password.Length < 6)
            return (false, "Mật khẩu phải có ít nhất 6 ký tự.");

        if (password.Length > 100)
            return (false, "Mật khẩu không được vượt quá 100 ký tự.");

        return (true, string.Empty);
    }
}