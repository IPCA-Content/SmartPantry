using SmartPantry.Models.Entities;
using SmartPantry.ViewModels.Common;
using System.Collections.ObjectModel;

namespace SmartPantry.ViewModels
{
    /// <summary>
    /// Represents the main window's view model.
    /// </summary>
    internal class MainViewModel: BaseViewModel
    {
        #region Properties

        /// <summary>
        /// Gets or sets the users displayed by the main window.
        /// </summary>
        public ObservableCollection<User> GridListUsers { get; set; }

        #endregion

        #region Constructors

        /// <summary>
        /// Loads the initial user list through the authentication service.
        /// </summary>
        public MainViewModel(IAuthService authService)
        {
            GridListUsers = authService.ListUsers();
        }

        #endregion
    }
}
