using SmartPantry.Models.Entities;
using SmartPantry.Models.Interfaces;
using SmartPantry.Models.Repositories;
using SmartPantry.Models.Services;
using SmartPantry.ViewModels.Interfaces;
using System.Collections.ObjectModel;

namespace SmartPantry.ViewModels.Services
{
    class AuthService : IAuthService
    {
        private IUserRepository _userRepository;

        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public ObservableCollection<User> ListUsers()
        {
            // UserService userService = new();
            return new ObservableCollection<User>(_userRepository.ListUsers());
            // add additional logic to filter or manipulate the list if needed
        }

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
    }
}
