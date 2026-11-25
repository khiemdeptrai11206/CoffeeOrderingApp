using AppQuanLyQuanCaPhe.Data;
using CoffeeOrderingApp;
using CoffeeOrderingApp.Presenters;
using CoffeeOrderingApp.Views.ViewPages.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Storage;

namespace AppQuanLyQuanCaPhe;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        using (var db = new AppDbContext())
        {
            var database = db.GetService<IRelationalDatabaseCreator>();
            if (!database.Exists() || !database.HasTables())
            {
                db.Database.Migrate();
            }

            DbSeeder.Seed(db);
        }

        using (var loginView = new LoginPage())
        {
            var presenter = new LoginPresenter(loginView);

            Application.Run(loginView);
        }
    }
}
