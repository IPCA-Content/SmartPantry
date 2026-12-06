using Microsoft.Extensions.DependencyInjection;
using SmartPantry.Models.Interfaces;
using SmartPantry.Models.Repositories;
using SmartPantry.Models.Services;
using SmartPantry.ViewModels;
using SmartPantry.ViewModels.Services;
using SmartPantry.Views;
using System.Windows;

namespace SmartPantry
{
    /// <summary>
    /// Starts the application and displays the login window.
    /// </summary>
    public partial class App : Application
    {
        #region Services

        /// <summary>
        /// Gets the service provider used to resolve application view models.
        /// </summary>
        public static IServiceProvider ServiceProvider { get; private set; }

        /// <summary>
        /// Registers the services and view models used by the application.
        /// </summary>
        public void ConfigureServices()
        {
            ServiceProvider = new ServiceCollection()
                 .AddSingleton<IAuthService, AuthService>()
                 .AddSingleton<IUserRepository, JsonUserRepository>()
                 .AddSingleton<MainViewModel>()
                 .AddSingleton<LoginViewModel>()
                 .AddSingleton<RegisterViewModel>()
                 .BuildServiceProvider();
        }

        #endregion

        #region Startup

        /// <summary>
        /// Displays the login window when the application starts.
        /// </summary>
        /// <param name="sender">The source of the startup event.</param>
        /// <param name="e">The startup event data.</param>
        protected void ApplicationStart(object sender, StartupEventArgs e)
        {
            ConfigureServices();

#if DEBUG
            LoginWindow loginWindow = new();
            loginWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            loginWindow.Show();
#else
            MainWindow mainWindow = new ();
            mainWindow.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            mainWindow.Show();
#endif

        }

        #endregion
    }

}
