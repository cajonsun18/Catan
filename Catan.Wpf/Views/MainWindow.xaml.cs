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
using Catan.Core.Logic;
using Catan.Wpf.ViewModels;
using Catan.Wpf.Views;

namespace Catan.Wpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            if (DataContext is MainViewModel vm)
            {
                vm.GameStarted += StartGameWindow;
            }
        }


        private void StartGameWindow(GameEngine gameEgine)
        {
            GameViewModel gameViewModel = new GameViewModel(gameEgine);
            GameWindow gameWindow = new GameWindow();
            gameWindow.DataContext = gameViewModel;
            gameWindow.Show();

            this.Close();
        }
    }
}