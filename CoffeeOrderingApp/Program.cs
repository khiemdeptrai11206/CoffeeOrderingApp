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

        LoginPage loginView = new LoginPage();
        LoginPresenter presenter = new LoginPresenter(loginView);
        
        using (var db = new AppDbContext())
        {
            try
            {
                db.Database.Migrate();
            }
            catch
            {
                db.Database.EnsureDeleted();
                db.Database.Migrate();
            }
            DbSeeder.Seed(db);
        }
        
        Application.Run(loginView);
    }
}
