using Catan.Core.Logic;
using Catan.Wpf.ViewModels;
using System.Windows;

namespace Catan.Wpf.Views
{
    /// <summary>
    /// Interaktionslogik für GameWindow.xaml
    /// </summary>
    public partial class GameWindow : Window
    {
        public GameWindow(GameViewModel gameViewModel)
        {
            InitializeComponent();

            DataContext = gameViewModel;
            gameViewModel.GameEnded += StartMainWindow;
            gameViewModel.GameRestarted += RestartGameWindow;
        }

        private void StartMainWindow()
        {
            // Hier muss der DataContext nicht extra gesetzt werden,
            // weil dieser über das MainWindow.xaml selbst gesetzt wird
            MainWindow mainwindow = new MainWindow();
            mainwindow.Show();

            this.Close();
        }

        private void RestartGameWindow(GameEngine newEngine)
        {
            GameViewModel gameViewModel = new GameViewModel(newEngine);
            GameWindow gameWindow = new GameWindow(gameViewModel);
            gameWindow.Show();

            this.Close();

        }
    }
}
