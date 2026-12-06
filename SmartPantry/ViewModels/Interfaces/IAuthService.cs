using SmartPantry.Models.Entities;
using System.Collections.ObjectModel;

namespace SmartPantry.ViewModels
{
    /// <summary>
    /// Defines account listing, registration, and credential checks for the UI.
    /// </summary>
    public interface IAuthService
    {
        #region Account Operations

        /// <summary>
        /// Gets the users available to display in the application.
        /// </summary>
        ObservableCollection<User> ListUsers();

        /// <summary>
        /// Registers an account after checking the supplied password confirmation.
        /// </summary>
        bool Register(string username, string password, string repeatPassword);

        /// <summary>
        /// Determines whether the supplied credentials match an existing account.
        /// </summary>
        bool Exists(string username, string password);

        #endregion
    }
}
