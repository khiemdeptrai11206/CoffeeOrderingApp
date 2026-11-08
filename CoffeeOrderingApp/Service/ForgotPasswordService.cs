using CoffeeOrderingApp.Models;

namespace AppQuanLyQuanCaPhe.Service;

public class ForgotPasswordService
{
    private readonly ForgotPasswordModel _model;

    public ForgotPasswordService(ForgotPasswordModel model)
    {
        _model = model;
    }

    public (bool Success, string Message) CheckAccount(string phone)
    {
        phone = phone.Trim();

        if (string.IsNullOrWhiteSpace(phone))
            return (false, "Vui lòng nhập số điện thoại.");

        if (phone.Length < 9 || !phone.All(char.IsDigit))
            return (false, "Số điện thoại không hợp lệ. Vui lòng chỉ nhập số.");

        if (!_model.AccountExists(phone))
            return (false, "Số điện thoại chưa được đăng ký trong hệ thống.");

        return (true, "Tài khoản đã được tìm thấy. Vui lòng liên hệ quản trị viên quầy để được cấp lại mật khẩu.");
    }

    public (bool MinLength, bool Uppercase, bool Digit, bool ConfirmationMatches)
        CheckNewPassword(string password, string confirmation)
    {
        bool minLength = password.Length >= 8;
        bool uppercase = password.Any(char.IsUpper);
        bool digit = password.Any(char.IsDigit);
        bool matches = password.Length > 0 &&
                       string.Equals(password, confirmation, StringComparison.Ordinal);
        return (minLength, uppercase, digit, matches);
    }
}
