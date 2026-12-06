

namespace SmartPantry.Models.Entities
{
    /// <summary>
    /// Represents an item stored in the pantry.
    /// </summary>
    public class Item
    {
        #region Properties

        /// <summary>
        /// Gets or sets the item's display name.
        /// </summary>
        public string? Name { get; set; }

        /// <summary>
        /// Gets or sets the item creation timestamp.
        /// </summary>
        public string? CreatedAt { get; set; }

        #endregion
    }
}
