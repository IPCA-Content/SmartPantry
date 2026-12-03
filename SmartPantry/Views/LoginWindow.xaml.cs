using SmartPantry.Models.Interfaces;
using SmartPantry.Models.Services;
using SmartPantry.ViewModels;
using System.Windows;

namespace SmartPantry.Views
{
    /// <summary>
    /// Displays the login interface.
    /// </summary>
    public partial class LoginWindow : Window
    {
        #region Constructors

        /// <summary>
        /// Initializes the login window and its view model.
        /// </summary>
        public LoginWindow()
        {
            IUserRepository userRepository = new JsonUserRepository();
            LoginViewModel loginViewModel = new(userRepository);
            DataContext = loginViewModel;
            InitializeComponent();
        }

        #endregion
    }
}
