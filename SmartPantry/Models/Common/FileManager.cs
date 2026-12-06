using SmartPantry.Models.Entities;
using SmartPantry.ViewModels.Common;
using System.IO;
using System.Text.Json;

namespace SmartPantry.Models.Common
{
    /// <summary>
    /// Reads and writes a collection of records as JSON at a configured path.
    /// </summary>
    internal class FileManager<T>
    {
        #region Fields

        private string _userBasePath = string.Empty;

        #endregion

        #region Constructors

        /// <summary>
        /// Creates a file manager for the specified data-file path.
        /// </summary>
        public FileManager(string filePath)
        {
            _userBasePath = filePath;
        }

        #endregion

        #region File Operations

        /// <summary>
        /// Reads and deserializes the stored collection, or returns an empty collection.
        /// </summary>
        public List<T> List()
        {
            try
            {
                //string filePath = Path.Combine(basePath, usersFileName);
                if (File.Exists(_userBasePath))
                {
                    string userString = File.ReadAllText(_userBasePath);
                    return JsonSerializer.Deserialize<List<T>>(userString);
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
            return new List<T>();
        }

        /// <summary>
        /// Serializes and writes the supplied collection to the configured path.
        /// </summary>
        public bool Create(List<T> obj)
        {
            if (obj == null)
            {
                return false;
            }

            try
            {
                JsonSerializerOptions options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                string userString = JsonSerializer.Serialize(obj, options);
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

        #endregion
    }
}
