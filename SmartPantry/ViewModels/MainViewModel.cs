using SmartPantry.Models.Entities;
using SmartPantry.Models.Interfaces;
using SmartPantry.Models.Repositories;
using SmartPantry.Models.Services;
using SmartPantry.ViewModels.Common;
using SmartPantry.ViewModels.Services;
using System.Collections.ObjectModel;

namespace SmartPantry.ViewModels
{
    /// <summary>
    /// Represents the main window's view model.
    /// </summary>
    internal class MainViewModel: BaseViewModel
    {
        public ObservableCollection<User> GridListUsers { get; set; }

        public MainViewModel(IUserRepository userRepository)
        {
            AuthService authService = new (userRepository);
            GridListUsers = authService.ListUsers();
        }
    }
}
