using Catan.Core.Enums;
using Catan.Core.Logic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace Catan.Wpf.ViewModels
{
    public partial class GameViewModel: ObservableObject
    {
        public GameEngine GameEngine { get; set; }

        public ResourceSupplyViewModel ResourceSupply { get; set; }
        public ObservableCollection<PlayerCardViewModel> Players { get; set; } = [];

        public GameViewModel(GameEngine gameEngine)
        {
            GameEngine = gameEngine;
            ResourceSupply = new ResourceSupplyViewModel(GameEngine.ResourceSupply);

            GameEngine.StateChanged += RefreshResourceSupplyAndPlayerCards;
            UpdatePlayerCount();
        }

        private void UpdatePlayerCount()
        {
            foreach (var player in GameEngine.Players.Values)
            {
                Players.Add(new PlayerCardViewModel(player));
            }

            DisplayPlayers();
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
