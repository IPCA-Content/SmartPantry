using CommunityToolkit.Mvvm.Input;
using SmartPantry.Models.Interfaces;
using SmartPantry.ViewModels.Common;
using SmartPantry.Views;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace SmartPantry.ViewModels
{
    /// <summary>
    /// Holds login state and opens the main window when login is requested.
    /// </summary>
    internal class LoginViewModel : BaseAuthViewModel
    {

        #region Properties

        /// <summary>
        /// Gets the command that opens the main window.
        /// </summary>
        public ICommand LoginCommand { get; }

        /// <summary>
        /// Gets the command that opens the registration window.
        /// </summary>
        public ICommand RegisterCommand { get; }

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes the login state and command.
        /// </summary>
        public LoginViewModel(IAuthService authService): base(authService)
        {
            LoginCommand = new RelayCommand(Login);
            RegisterCommand = new RelayCommand(Register);
        }

        #endregion

    }
}
