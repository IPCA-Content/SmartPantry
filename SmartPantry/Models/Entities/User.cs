

namespace SmartPantry.Models.Entities
{
    /// <summary>
    /// Stores the account details used by the application.
    /// </summary>
    public class User
    {
        #region Properties

        /// <summary>
        /// Gets or sets the account's username.
        /// </summary>
        public string? Username { get; set; }

        /// <summary>
        /// Gets or sets the account's password value.
        /// </summary>
        public string? Password { get; set; }

        /// <summary>
        /// Gets or sets the account creation timestamp.
        /// </summary>
        public string? CreatedAt { get; set; }

        #endregion
    }
}
