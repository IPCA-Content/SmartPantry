
using SmartPantry.Models.Common;
using SmartPantry.Models.Entities;
using SmartPantry.Models.Interfaces;
using SmartPantry.ViewModels.Common;
using System.IO;
using System.Text.Json;

namespace SmartPantry.Models.Services
{
    /// <summary>
    /// Persists pantry item records in a JSON file.
    /// </summary>
    public class JsonItemRepository: IItemRepository
    {
        #region Fields

        private string _itemBasePath = string.Empty;
        private FileManager<Item> _fileManager;

        #endregion

        #region Constructors

        /// <summary>
        /// Resolves the item data file and prepares its file manager.
        /// </summary>
        public JsonItemRepository()
        {
            FileNameManager? instance = FileNameManager.Instance;

            _itemBasePath = instance.GetFilePath(instance.ItemsFileName);

            _fileManager = new FileManager<Item>(_itemBasePath);
        }

        #endregion

        #region IItemRepository Members

        /// <summary>
        /// Retrieves the item records from the JSON file.
        /// </summary>
        public List<Item> ListItem()
        {
            try
            {
                return _fileManager.List();
            }
            catch (IOException ex)
            {
                // Handle io exception log diff
            }
            catch (Exception ex)
            {
                // Handle exception
            }
            return new List<Item>();
        }

        /// <summary>
        /// Adds a pantry item with the specified name and creation time.
        /// </summary>
        public bool CreateItem(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                return false;
            }

            List<Item> existingItems = ListItem();

            Item newItem = new Item
            {
                Name = name,
                CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            };

            existingItems.Add(newItem);
                
            try
            {
                _fileManager.Create(existingItems);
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
