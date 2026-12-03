using SmartPantry.Models.Interfaces;
using SmartPantry.Models.Services;
using SmartPantry.ViewModels;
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
            IUserRepository userRepository = new JsonUserRepository();
            RegisterViewModel registerViewModel = new(userRepository);
            DataContext = registerViewModel;
            InitializeComponent();
        }

        #endregion
    }
}
