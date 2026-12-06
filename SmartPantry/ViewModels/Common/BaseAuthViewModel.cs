using SmartPantry.Models.Interfaces;
using SmartPantry.Models.Repositories;
using SmartPantry.Models.Services;
using SmartPantry.ViewModels.Services;
using SmartPantry.Views;
using System.Windows;

namespace SmartPantry.ViewModels.Common
{
    /// <summary>
    /// Shares authentication state and actions between login and registration view models.
    /// </summary>
    internal abstract class BaseAuthViewModel : BaseViewModel
    {
        #region Fields

        private IAuthService _authService;

        protected string _username = string.Empty;

        protected string _password = string.Empty;

        protected string _password_repeat = string.Empty;

        #endregion

        #region Properties

        /// <summary>
        /// Gets or sets the username entered for login.
        /// </summary>
        public string Username
        {
            get => _username;
            set
            {
                _username = value;
                OnPropertyChanged(nameof(Username));
                //ValidateProperty(nameof(Username), value);
            }
        }

        /// <summary>
        /// Gets or sets the password entered by the user.
        /// </summary>
        public string Password
        {
            get => _password;
            set
            {
                _password = value;
                OnPropertyChanged(nameof(Password));
                //ValidateProperty(nameof(Password), value);
            }
        }

        /// <summary>
        /// Gets or sets the repeated password entered during registration.
        /// </summary>
        public string PasswordRepeat
        {
            get => _password_repeat;
            set
            {
                _password_repeat = value;
                OnPropertyChanged(nameof(PasswordRepeat));
                //ValidateProperty(nameof(PasswordRepeat), value);
            }
        }

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes shared authentication state with its service dependency.
        /// </summary>
        protected BaseAuthViewModel(IAuthService authService)
        {
            _authService = authService;
        }

        #endregion


        #region Methods

        /// <summary>
        /// Opens the main window and closes the login window if it is open.
        /// </summary>
        protected void Login()
        {
            bool result = _authService.Exists(_username, _password);

            if (!result)
            {
                MessageBox.Show("Login failed. Please check your username and password and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Window? loginWindow = Application.Current.Windows.OfType<LoginWindow>().FirstOrDefault();

            MainWindow mainWindow = new()
            {
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            mainWindow.Show();

            loginWindow?.Close();
        }

        /// <summary>
        /// Opens the registration window and closes the login window if it is open.
        /// </summary>
        protected void Register()
        {
            Window? loginWindow = Application.Current.Windows.OfType<LoginWindow>().FirstOrDefault();

            RegisterWindow registerWindow = new()
            {
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            registerWindow.Show();

            loginWindow?.Close();
        }

        /// <summary>
        /// Registers the entered credentials and returns to login after success.
        /// </summary>
        protected void RegisterLogin()
        {
            bool result = _authService.Register(_username, _password, _password_repeat);

            if (!result)
            {
                MessageBox.Show("Registration failed. Please check your input and try again.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Window? registerWindow = Application.Current.Windows.OfType<RegisterWindow>().FirstOrDefault();

            LoginWindow loginWindow = new()
            {
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            loginWindow.Show();

            registerWindow?.Close();
        }


        #endregion
    }
}
