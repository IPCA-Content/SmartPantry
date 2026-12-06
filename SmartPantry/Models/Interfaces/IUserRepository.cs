using SmartPantry.Models.Entities;

namespace SmartPantry.Models.Interfaces
{
    /// <summary>
    /// Defines persistence operations for user accounts.
    /// </summary>
    public interface IUserRepository
    {
        #region User Operations

        /// <summary>
        /// Retrieves all users from the repository.
        /// </summary>
        List<User> ListUsers();

        /// <summary>
        /// Adds a user with the supplied credentials to the repository.
        /// </summary>
        bool CreateUser(string username, string password);

        #endregion
    }
}
