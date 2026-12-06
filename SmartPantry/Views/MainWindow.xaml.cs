using Microsoft.Extensions.DependencyInjection;
using SmartPantry.ViewModels;
using System.Windows;

namespace SmartPantry
{
    /// <summary>
    /// Displays the main application interface.
    /// </summary>
    public partial class MainWindow : Window
    {
        #region Constructors

        /// <summary>
        /// Initializes the main window.
        /// </summary>
        public MainWindow()
        {
            DataContext = App.ServiceProvider.GetRequiredService<MainViewModel>();
            InitializeComponent();
        }

        #endregion
    }
}