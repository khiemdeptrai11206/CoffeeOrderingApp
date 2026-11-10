using AppQuanLyQuanCaPhe.Data;
using AppQuanLyQuanCaPhe.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Enum = CoffeeOrderingApp.Utils.Enum;

namespace AppQuanLyQuanCaPhe.Service;

public class AuthService
{
    public (bool Success, string Message, User? User) Authenticate(string phone, string password,
        string selectedRoleText)
    {
        using var db = new AppDbContext();

        var user = db.Users.FirstOrDefault(u => u.Phone == phone);
        if (user == null)
        {
            return (false, "Số điện thoại chưa được đăng ký trong hệ thống", null);
        }

        if (user.Status == Enum.UserStatus.Banned)
        {
            return (false, "Tài khoản của bạn đã bị khóa!", null);
        }

        if (user.Status == Enum.UserStatus.Inactive)
        {
            return (false, "Tài khoản chưa được kích hoạt", null);
        }

        Enum.UserRole userRole = selectedRoleText switch
        {
            "Quản lý" => Enum.UserRole.Manager,
            "Nhân viên" => Enum.UserRole.Staff,
            _ => Enum.UserRole.Customer,
        };

        bool isPasswordValid = BCrypt.Net.BCrypt.Verify(password, user.PasswordHash);
        if (!isPasswordValid)
        {
            return (false, "Mật khẩu không chính xác", null);
        }

        return (true, "Đăng nhập thành công!", user);
    }

    public (bool Success, string Message, User? User) Register(string name, string phone, string password, Enum.UserRole role = Enum.UserRole.Customer)
    {
        if (string.IsNullOrWhiteSpace(name)) return (false, "Vui lòng nhập họ và tên.", null);
        if (string.IsNullOrWhiteSpace(phone)) return (false, "Vui lòng nhập số điện thoạt", null);
        if (string.IsNullOrWhiteSpace(password)) return (false, "Vui lòng nhập mật khẩu.", null);
        using var db = new AppDbContext();

        try
        {
            bool phoneExist = db.Users.Any(u => u.Phone == phone.Trim());
            if (phoneExist)
            {
                return (false, "Số điện thoại đã được đăng ký.", null);
            }

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

            var newUser = new User
            {
                Name = name.Trim(),
                Phone = phone.Trim(),
                PasswordHash = passwordHash,
                Role = role,
                Status = Enum.UserStatus.Active,
                Points = 0,
                CreatedAt = DateTime.Now
            };
            db.Users.Add(newUser);
            db.SaveChanges();
            return (true, "Đăng ký tài khoản thành công.", newUser);
        }
        catch(Exception e)
        {
            return (false, $"Lỗi: {e.Message}", null);
        }
    }

    public (bool Success, string Message) SendOTP(string phone)
    {
        if (string.IsNullOrWhiteSpace(phone)) return (false, "Vui lòng nhập số điện thoại.");

        using var db = new AppDbContext();

        bool phoneExist = db.Users.Any(u => u.Phone == phone.Trim());
        if (!phoneExist)
        {
            return (false, "Số điện thoại chưa được đăng ký tài khoản.");
        }

        return (true, "Đã gửi OTP đến số điện thoại của bạn");
    }

    public (bool Success, string Message) SendPassword(string otp)
    {
        string code = otp?.Trim() ?? string.Empty;

        if (code.Length != 6 || !code.All(char.IsDigit))
        {
            return (false, "Mã OTP không hợp lệ. Vui lòng nhập 6 chữ số");
        }

        return (true, "Nhập otp thành công");
    }

    public (bool Success, string Message) resetPassword(string phone, string newPassword)
    {
        if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 8)
        {
            return (false, "Mật khẩu mới phải có 8 ký tự.");
        }

        using var db = new AppDbContext();

        try
        {
            var user = db.Users.FirstOrDefault(u => u.Phone == phone.Trim());
            if (user == null)
            {
                return (false, "Không tìm thấy người dùng.");
            }

            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            db.SaveChanges();

            return (true, "Đổi mật khẩu thành công");
        }
        catch(Exception e)  
        {
            return (false, $"Lỗi cập nhật mật khẩu: {e.Message}");
        }
    }

    public (bool Success, string Message) logout()
    {
        CoffeeOrderingApp.Utils.UserSession.logout();
        return (true, "Đăng xuất thành công.");
    }
}