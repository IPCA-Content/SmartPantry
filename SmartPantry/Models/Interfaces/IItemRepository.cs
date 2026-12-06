using SmartPantry.Models.Entities;

namespace SmartPantry.Models.Interfaces
{
    /// <summary>
    /// Defines persistence operations for pantry items.
    /// </summary>
    public interface IItemRepository
    {
        #region Item Operations

        /// <summary>
        /// Retrieves all items from the repository.
        /// </summary>
        List<Item> ListItem();

        /// <summary>
        /// Adds an item with the specified name to the repository.
        /// </summary>
        bool CreateItem(string name);

        #endregion
    }
}
