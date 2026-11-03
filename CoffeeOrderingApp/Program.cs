
using CoffeeOrderingApp.Controllers;

namespace AppQuanLyQuanCaPhe
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            AuthController controller = new AuthController();

            controller.Run();
        }
    }
}