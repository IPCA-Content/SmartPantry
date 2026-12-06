using System.IO;

namespace SmartPantry.ViewModels.Common
{
    /// <summary>
    /// Provides shared names and paths for application data files.
    /// </summary>
    public sealed class FileNameManager
    {
        #region Configuration

        private string basePath = Path.Combine("." + Path.DirectorySeparatorChar, "Data");

        /// <summary>
        /// Gets the file name used to store user records.
        /// </summary>
        public string UsersFileName = "users.json";

        /// <summary>
        /// Gets the file name used to store pantry items.
        /// </summary>
        public string ItemsFileName = "items.json";

        #endregion

        #region Singleton

        private static readonly Lazy<FileNameManager> instance =
            new(() => new FileNameManager());

        /// <summary>
        /// Prevents callers from creating additional path-manager instances.
        /// </summary>
        private FileNameManager()
        {
            if (!Directory.Exists(basePath))
            {
                Directory.CreateDirectory(basePath);
            }
        }

        /// <summary>
        /// Gets the shared path manager.
        /// </summary>
        public static FileNameManager Instance => instance.Value;

        #endregion

        #region Path Operations

        /// <summary>
        /// Creates the data directory when needed and returns a path for the file name.
        /// </summary>
        public string GetFilePath(string fileName) {

            if (string.IsNullOrEmpty(fileName))
            {
                return string.Empty;
            }

            return Path.Combine(basePath, fileName);
        }

        #endregion
    }
}
