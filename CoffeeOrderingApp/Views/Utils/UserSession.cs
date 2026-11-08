using AppQuanLyQuanCaPhe.Models.Entities;

namespace CoffeeOrderingApp.Utils;

public class UserSession
{
    public static User? CurrentUser { get; private set; }

    public static void login(User user)
    {
        CurrentUser = user;
    }

    public static void logout()
    {
        CurrentUser = null;
    }

    public static bool isLoggedIn()
    {
        return CurrentUser != null;
    }
}