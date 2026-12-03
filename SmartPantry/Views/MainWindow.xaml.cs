using SmartPantry.Models.Interfaces;
using SmartPantry.Models.Services;
using SmartPantry.ViewModels;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SmartPantry
{
    /// <summary>
    /// Displays the main application interface.
    /// </summary>
    public partial class MainWindow : Window
    {
        #region Constructors

        /// <summary>
        /// Initializes the main window.
        /// </summary>
        public MainWindow()
        {
            IUserRepository userRepository = new JsonUserRepository();
            MainViewModel mainViewModel = new (userRepository);
            DataContext = mainViewModel;
            InitializeComponent();
        }

        #endregion
    }
}