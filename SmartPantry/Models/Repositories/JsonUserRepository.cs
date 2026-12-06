
using SmartPantry.Models.Common;
using SmartPantry.Models.Entities;
using SmartPantry.Models.Interfaces;
using SmartPantry.ViewModels.Common;
using System.IO;
using System.Text.Json;

namespace SmartPantry.Models.Services
{
    /// <summary>
    /// Persists user records in a JSON file.
    /// </summary>
    public class JsonUserRepository: IUserRepository
    {
        #region Fields

        //const string usersFileName = "users.json";
        //string basePath = Path.Combine("." +  Path.DirectorySeparatorChar, "Data");

        private string _userBasePath = string.Empty;
        private FileManager<User> _fileManager;

        #endregion

        #region Constructors

        /// <summary>
        /// Resolves the user data file and prepares its file manager.
        /// </summary>
        public JsonUserRepository()
        {
            FileNameManager? instance = FileNameManager.Instance;

            _userBasePath = instance.GetFilePath(instance.UsersFileName);

            _fileManager = new FileManager<User>(_userBasePath);
        }

        #endregion

        #region IUserRepository Members

        /// <summary>
        /// Retrieves the user records from the JSON file.
        /// </summary>
        public List<User> ListUsers()
        {
            try
            {
                return _fileManager.List();
            }
            catch (IOException ex)
            {
                // Handle io exception log diff
            }
            catch (Exception ex)
            {
                // Handle exception
            }
            return new List<User>();
        }

        /// <summary>
        /// Adds a user with the supplied credentials and creation time.
        /// </summary>
        public bool CreateUser(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                return false;
            }

            List<User> existingUsers = ListUsers();

            User newUser = new User
            {
                Username = username,
                Password = password,
                CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };

            existingUsers.Add(newUser);

            try
            {
                _fileManager.Create(existingUsers);
            }
            catch (IOException ex)
            {
                // Handle io exception log diff
                return false;
            }
            catch (Exception ex)
            {
                // Handle exception
                return false;
            }

            return true;
        }

        #endregion
    }
}
