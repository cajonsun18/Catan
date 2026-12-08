using Catan.Core.Enums;
using Catan.Core.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Catan.Wpf.ViewModels
{
    public partial class PlayerCardViewModel : ObservableObject
    {
        private Player player;

        [ObservableProperty]
        private string name;

        [ObservableProperty]
        private PlayerColor color;

        [ObservableProperty]
        private int victoryPoints;

        [ObservableProperty]
        private int wood;
        [ObservableProperty]
        private int brick;
        [ObservableProperty]
        private int wool;
        [ObservableProperty]
        private int grain;
        [ObservableProperty]
        private int ore;
        [ObservableProperty]
        private int remainingRoads;
        [ObservableProperty]
        private int remainingSettlements;
        [ObservableProperty]
        private int remainingCities;

        public PlayerCardViewModel(Player player)
        {
            this.player = player;
            name = player.Name;
            color = player.Color;
            System.Diagnostics.Debug.WriteLine("PlayerColor: " + color);
            Refresh();
        }

        // Diese Methode wird benötigt, damit die Daten aus dem Spielerobjekt 
        // an die einzelnen Resourcen usw. weitergegeben werden. Nur dann
        // bekommt die UI mit, dass sich die Daten verändert haben.
        // Das hängt damit zusammen, dass ein Dictionary oder Liste nicht die 
        // Interfaces INotifyPropertyChanged oder INotifyCollectionChanged
        // implementieren. Diese sind aber dafür zuständig, dass die UI aktualisiert
        // wird
        public void Refresh()
        {
            VictoryPoints = player.VictoryPoints;
            Wood = player.Resources[ResourceType.Wood];
            Brick = player.Resources[ResourceType.Brick];
            Wool = player.Resources[ResourceType.Wool];
            Grain = player.Resources[ResourceType.Grain];
            Ore = player.Resources[ResourceType.Ore];
            RemainingRoads = player.RemainingRoads;
            RemainingSettlements = player.RemainingSettlements;
            RemainingCities = player.RemainingCities;
        }

        public override string ToString()
        {
            return string.Format(
                "Wood: {0}; Brick: {1}; Wool: {2}; Grain: {3}; Ore: {4};",  Wood, Brick, Wool, Grain, Ore);
        }
    }
}
