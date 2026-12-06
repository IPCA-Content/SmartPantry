using Microsoft.Extensions.DependencyInjection;
using SmartPantry.Models.Interfaces;
using SmartPantry.Models.Services;
using SmartPantry.ViewModels;
using SmartPantry.ViewModels.Services;
using System.Windows;

namespace SmartPantry.Views
{
    /// <summary>
    /// Displays the registration interface.
    /// </summary>
    public partial class RegisterWindow : Window
    {
        #region Constructors

        /// <summary>
        /// Initializes the registration window.
        /// </summary>
        public RegisterWindow()
        {
            DataContext = App.ServiceProvider.GetRequiredService<RegisterViewModel>();
            InitializeComponent();
        }

        #endregion
    }
}
