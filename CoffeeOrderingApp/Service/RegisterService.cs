namespace AppQuanLyQuanCaPhe.Service;

public class RegisterService
{
    public (bool Success, string Message) Validate(string fullName, string phone, string password)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            return (false, "Vui lòng nhập họ và tên.");

        if (phone.Length < 9 || !phone.All(char.IsDigit))
            return (false, "Vui lòng nhập số điện thoại hợp lệ.");

        if (password.Length < 8)
            return (false, "Mật khẩu cần có ít nhất 8 ký tự.");

        return (true, "Giao diện đã sẵn sàng. Chức năng lưu tài khoản chưa được kết nối.");
    }
}
