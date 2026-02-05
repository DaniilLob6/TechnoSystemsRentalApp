using System.Windows;

namespace TechnoSystemsRentalApp
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Инициализация базы данных (при необходимости)
            // DatabaseInitializer.Initialize();
        }
    }
}