using Catan.Core.Enums;
using Catan.Core.Models;

namespace Catan.Core.Logic
{
    public class GameEngine
    {
        public event Action? StateChanged;

        public Dictionary<int, Player> Players { get; set; } = new Dictionary<int, Player>();
        public int SelectedVictoryPoints { get; set; }

        public GameEngine(Dictionary<int, Player> players, int selectedVictoryPoints)
        {
            Players = players;
            SelectedVictoryPoints = selectedVictoryPoints;
        }

        public void AddResources(int playerId, ResourceType resource, int amount)
        {
            if (Players.ContainsKey(playerId))
            {
                Players[playerId].Resources[resource] += amount;
                StateChanged?.Invoke();
            }
        }
    }
}
