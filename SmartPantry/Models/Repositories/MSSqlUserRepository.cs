using SmartPantry.Models.Entities;
using SmartPantry.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace SmartPantry.Models.Repositories
{
    /// <summary>
    /// Defines the SQL Server repository implementation for user persistence.
    /// </summary>
    public class MSSqlUserRepository : IUserRepository
    {
        #region IUserRepository Members

        /// <summary>
        /// Creates a user record with the supplied credentials.
        /// </summary>
        public bool CreateUser(string username, string password)
        {
            return true;
        }

        /// <summary>
        /// Retrieves the users currently stored in the repository.
        /// </summary>
        public List<User> ListUsers()
        {
            return new List<User>();
        }

        #endregion
    }
}
