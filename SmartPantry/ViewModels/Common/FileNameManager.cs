using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace SmartPantry.ViewModels.Common
{
    public sealed class FileNameManager
    {
        string basePath = Path.Combine("." + Path.DirectorySeparatorChar, "Data");

        private static readonly Lazy<FileNameManager> instance =
            new(() => new FileNameManager());

        public string UsersFileName = "users.json";

        private FileNameManager(){}

        public static FileNameManager Instance => instance.Value;

        public string GetFilePath(string fileName) {

            if (string.IsNullOrEmpty(fileName))
            {
                return string.Empty;
            }

            if (!Directory.Exists(basePath))
            {
                Directory.CreateDirectory(basePath);
            }

            return Path.Combine(basePath, fileName);
        }

    }
}
