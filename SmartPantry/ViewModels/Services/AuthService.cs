using SmartPantry.Models.Entities;
using SmartPantry.Models.Interfaces;
using SmartPantry.Models.Repositories;
using SmartPantry.Models.Services;
using SmartPantry.ViewModels.Interfaces;
using System.Collections.ObjectModel;

namespace SmartPantry.ViewModels.Services
{
    /// <summary>
    /// Implements account operations using the configured user repository.
    /// </summary>
    class AuthService : IAuthService
    {
        #region Fields

        private IUserRepository _userRepository;

        #endregion

        #region Constructors

        /// <summary>
        /// Creates the authentication service with its user-data dependency.
        /// </summary>
        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        #endregion

        #region IAuthService Members

        /// <summary>
        /// Returns repository users in a collection suitable for data binding.
        /// </summary>
        public ObservableCollection<User> ListUsers()
        {
            // UserService userService = new();
            return new ObservableCollection<User>(_userRepository.ListUsers());
            // add additional logic to filter or manipulate the list if needed
        }

        /// <summary>
        /// Validates the registration fields and creates the user account.
        /// </summary>
        public bool Register(string username, string password, string repeatPassword)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(repeatPassword))
            {
                return false;
            }

            if (password != repeatPassword)
            {
                return false;
            }

            // call the UserService to create the user
            // UserService userService = new (); // temp
            return _userRepository.CreateUser(username, password);
        }

        /// <summary>
        /// Checks whether the repository contains the supplied credentials.
        /// </summary>
        public bool Exists(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                return false;
            }

            // UserService userService = new();
            List<User> users = _userRepository.ListUsers();

            foreach (User user in users)
            {
                if (user.Username == username && user.Password == password)
                {
                    return true;
                }
            }

            //User? user = users.FirstOrDefault(u => u.Username == username && u.Password == password);
            //return user != null;
            return false;
        }

        #endregion
    }
}
