using Catan.Core.Enums;
using Catan.Core.Models;

namespace Catan.Core.Logic
{
    public class GameEngine
    {
        public event Action? StateChanged;

        public Dictionary<int, Player> Players { get; set; } = new Dictionary<int, Player>();
        public int SelectedVictoryPoints { get; set; }
        public ResourceSupply ResourceSupply { get;}

        public List<HexTile> Tiles { get; }

        public GameEngine(Dictionary<int, Player> players, int selectedVictoryPoints)
        {
            Players = players;
            SelectedVictoryPoints = selectedVictoryPoints;

            Tiles = BoardGenerator.GenerateBoard();
            ResourceSupply = new ResourceSupply();
        }

        public void AddResources(int playerId, ResourceType resource, int amount)
        {
            if (Players.ContainsKey(playerId))
            {
                if(ResourceSupply.pickResources(resource, amount))
                {
                    Players[playerId].Resources[resource] += amount;
                    StateChanged?.Invoke();
                }
            }
        }
    }
}
