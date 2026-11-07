using AppQuanLyQuanCaPhe.Data;
using Microsoft.EntityFrameworkCore;

namespace CoffeeOrderingApp.Models;

// Model đọc dữ liệu tài khoản từ SQLite; không xử lý giao diện.
public class ForgotPasswordModel
{
    public bool AccountExists(string phone)
    {
        using var db = new AppDbContext();
        return db.Users.AsNoTracking().Any(user => user.Phone == phone);
    }
}
