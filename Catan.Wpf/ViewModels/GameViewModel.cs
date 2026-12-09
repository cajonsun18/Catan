using Catan.Core.Enums;
using Catan.Core.Logic;
using CommunityToolkit.Mvvm.Input;
using System.Diagnostics;

namespace Catan.Wpf.ViewModels
{
    public partial class GameViewModel
    {
        public GameEngine GameEngine { get; set; }

        // Diese drei dienen als Bindeglied zwischen dem Code aus Catan.Core und Catan.Wpf
        // Es sollte im Catan.Core kein Wpf Code vorhanden sein, wie z.B. ObservableProperty
        // Aus diesem Grund wurden die ViewModel Klassen (PlayerCardViewModel etc.)angelegt. 
        public ResourceSupplyViewModel ResourceSupply { get; set; }
        public List<PlayerCardViewModel> Players { get;} = [];
        public List<HexTileViewModel> Tiles { get;} = [];

        public GameViewModel(GameEngine gameEngine)
        {
            GameEngine = gameEngine;
            ResourceSupply = new ResourceSupplyViewModel(GameEngine.ResourceSupply);

            GameEngine.StateChanged += RefreshResourceSupplyAndPlayerCards;
            UpdatePlayerCount();
            CreateBoard();
        }

        private void UpdatePlayerCount()
        {
            foreach (var player in GameEngine.Players.Values)
            {
                Players.Add(new PlayerCardViewModel(player));
            }

            DisplayPlayers();
        }

        private void CreateBoard()
        {
            foreach (var tile in GameEngine.Tiles)
            {
                Tiles.Add(new HexTileViewModel(tile));
            }
        }

        [RelayCommand]
        private void AddResources()
        {
            Debug.WriteLine("Ich möchte Ressourcen hinzufügen");
            for (int i = 0; i < GameEngine.Players.Count; i++)
            {
                GameEngine.AddResources(GameEngine.Players[i].Id, ResourceType.Grain, 1);
                Debug.WriteLine($"{GameEngine.Players[i]}: {GameEngine.Players[i].Resources[ResourceType.Grain]} Grain");
            }
        }

        // Refreshed alle PlayerCardUserControls
        private void RefreshResourceSupplyAndPlayerCards()
        {
            ResourceSupply.Refresh();

            foreach (var player in Players)
            {
                player.Refresh();
            }
        }

        private void DisplayPlayers()
        {
            Debug.WriteLine($"--- Spielerliste im GameView ({Players.Count} Einträge) ---");

            foreach (var player in Players)
            {
                Debug.WriteLine(player);
            }
        }
    }
}
