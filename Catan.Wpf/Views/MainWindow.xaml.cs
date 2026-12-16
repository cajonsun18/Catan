using System.Windows;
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
            GameWindow gameWindow = new GameWindow(gameViewModel);
            gameWindow.Show();

            this.Close();
        }
    }
}