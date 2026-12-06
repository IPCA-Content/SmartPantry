
namespace SmartPantry.ViewModels.Interfaces
{
    /// <summary>
    /// Exposes the file locations used by persistence services.
    /// </summary>
    public interface IFilePathManager
    {
        #region File Paths

        /// <summary>
        /// Gets the path to the user data file.
        /// </summary>
        string UsersFilePath { get; }

        #endregion
    }
}
