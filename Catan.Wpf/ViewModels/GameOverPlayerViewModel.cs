using Catan.Core.Enums;
using Catan.Core.Models;

namespace Catan.Wpf.ViewModels
{
    public class GameOverPlayerViewModel
    {
        public int Rank { get; }
        public string Name { get; }
        public PlayerColor Color { get; }
        public int VictoryPoints { get; }

        public GameOverPlayerViewModel(int rank, Player player)
        {
            Rank = rank;
            Name = player.Name;
            Color = player.Color;
            VictoryPoints = player.VictoryPoints;
        }
    }
}
