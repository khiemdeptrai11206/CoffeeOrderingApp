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
}