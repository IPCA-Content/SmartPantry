using CommunityToolkit.Mvvm.Input;
using SmartPantry.Models.Interfaces;
using SmartPantry.ViewModels.Common;
using System.Windows.Input;

namespace SmartPantry.ViewModels
{
    /// <summary>
    /// Represents the registration window's view model.
    /// </summary>
    internal class RegisterViewModel : BaseAuthViewModel
    {
        #region Properties

        /// <summary>
        /// Gets the command used to return to the login window.
        /// </summary>
        public ICommand? LoginCommand { get; }

        /// <summary>
        /// Gets the command that submits the registration details.
        /// </summary>
        public ICommand? RegisterCommand { get; }

        #endregion

        #region Constructors

        /// <summary>
        /// Initializes the registration state and command.
        /// </summary>
        public RegisterViewModel(IAuthService authService): base(authService)
        {
            RegisterCommand = new RelayCommand(RegisterLogin);
        }

        #endregion
    }
}
