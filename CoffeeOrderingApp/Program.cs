using AppQuanLyQuanCaPhe.Data;
using CoffeeOrderingApp;
using CoffeeOrderingApp.Presenters;
using CoffeeOrderingApp.Views.ViewPages.Auth;
using Microsoft.EntityFrameworkCore;

namespace AppQuanLyQuanCaPhe;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        using (var db = new AppDbContext())
        {
            DbSeeder.Seed(db);
        }

        using (var loginView = new LoginPage())
        {
            var presenter = new LoginPresenter(loginView);

            Application.Run(loginView);
        }
    }
}