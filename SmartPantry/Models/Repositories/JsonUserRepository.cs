
using SmartPantry.Models.Entities;
using SmartPantry.Models.Interfaces;
using SmartPantry.ViewModels.Common;
using System.IO;
using System.Text.Json;

namespace SmartPantry.Models.Services
{
    public class JsonUserRepository: IUserRepository
    {
        //const string usersFileName = "users.json";
        //string basePath = Path.Combine("." +  Path.DirectorySeparatorChar, "Data");

        private string _userBasePath = string.Empty;

        public JsonUserRepository()
        {
            FileNameManager? instance = FileNameManager.Instance;

            _userBasePath = instance.GetFilePath(instance.UsersFileName);
        }

        public List<User> ListUsers()
        {
            try
            {
                //string filePath = Path.Combine(basePath, usersFileName);
                if (File.Exists(_userBasePath))
                {
                    string userString = File.ReadAllText(_userBasePath);
                    return JsonSerializer.Deserialize<List<User>>(userString);
                }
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
                JsonSerializerOptions options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                string userString = JsonSerializer.Serialize(existingUsers, options);
                File.WriteAllText(_userBasePath, userString);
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
    }
}
