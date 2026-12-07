using Catan.Core.Enums;
using Catan.Core.Logic;
using Catan.Core.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text;

namespace Catan.Wpf.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        public event Action<GameEngine> GameStarted;


        public int[] PlayerCounts { get; } = [2, 3, 4];
        public int[] VictoryPointOptions { get; } = [10, 11, 12, 13, 14];

        // ObservableProperty ist notwendig, damit die UI mit-
        // bekommt, dass sich der Wert geändert hat
        [ObservableProperty]
        private int selectedPlayerCount;

        [ObservableProperty]
        private int selectedVictoryPoints;

        public ObservableCollection<PlayerSetupViewModel> Players { get; set; } = [];

        public MainViewModel()
        {
            SelectedPlayerCount = PlayerCounts[0];
            selectedVictoryPoints = VictoryPointOptions[0];

            UpdatePlayerCount(SelectedPlayerCount);
        }

        // Wird automatisch mitgeliefert, wenn man eine 
        // ObservableProperty erstellt. Einfach folgendes
        // eingeben: partial void On
        // und Strg + Leerzeichen drücken. Dann gibt es 
        // Autocomplete Vorschläge
        partial void OnSelectedPlayerCountChanged(int value)
        {
            UpdatePlayerCount(value);
        }

        private void UpdatePlayerCount(int targetCount)
        {
            if (Players.Count < targetCount)
            {
                for (int i = Players.Count; i < targetCount; i++)
                {
                    Players.Add(new PlayerSetupViewModel
                    {
                        PlayerName = $"Spieler {i}",
                        SelectedColor = PlayerSetupViewModel.AvailableColors[i]
                    });
                }
            }
            else if(Players.Count > targetCount)
            {
                for (int i = Players.Count; i > targetCount; i--)
                {
                    Players.RemoveAt(i-1);
                }
            }

            DisplayPlayers();
        }


        [RelayCommand]
        private void StartGame()
        {
            Dictionary<int, Player> player = new Dictionary<int, Player>();

            for (int i = 0; i < Players.Count; i++)
            {
                player.Add(i, new Player(i, Players[i].PlayerName, Players[i].SelectedColor));
            }

            GameEngine gameEngine = new GameEngine(player, SelectedVictoryPoints);

            // Hier später z. B. prüfen, ob Namen/Farben gültig sind
            GameStarted?.Invoke(gameEngine);
        }

        private void DisplayPlayers()
        {
            Debug.WriteLine($"--- Spielerliste ({Players.Count} Einträge) ---");

            foreach (var player in Players)
            {
                Debug.WriteLine(player);
            }
        }
    }
}
