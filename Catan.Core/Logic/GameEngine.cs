using Catan.Core.Enums;
using Catan.Core.Models;
using System.Diagnostics;

namespace Catan.Core.Logic
{
    public class GameEngine
    {
        public event Action? ResourcesChanged;
        public event Action? DiceRolled;
        public event Action? PhaseChanged;
        private readonly List<Player> players;
        public IReadOnlyList<Player> Players => players;
        public int VictoryPointsToWin { get;}
        public ResourceSupply ResourceSupply { get;}
        private readonly List<HexTile> tiles;
        // Über die dieses Interface wird verhindert, dass von außen Werte in der Liste geändert
        // werden können. Dies wäre möglich, da List<HexTile> ein Referenztype ist und man über
        // get die referenz bekommt und dadurch selbst bei einer reinen getter Property noch die
        // Werte ändern könnte.  
        public IReadOnlyList<HexTile> Tiles => tiles;

        private readonly List<Edge> edges;
        public IReadOnlyList<Edge> Edges => edges;

        private readonly List<Vertex> vertices;
        public IReadOnlyList<Vertex> Vertices => vertices;


        private static  readonly Dictionary<TerrainType, ResourceType> resourceAtTerrain = new Dictionary<TerrainType, ResourceType>
                                                            {
                                                                { TerrainType.Forest, ResourceType.Wood },
                                                                { TerrainType.Hills, ResourceType.Brick },
                                                                { TerrainType.Pasture, ResourceType.Wool },
                                                                { TerrainType.Fields, ResourceType.Grain },
                                                                { TerrainType.Mountains, ResourceType.Ore },
                                                            };

        public GamePhase CurrentPhase { get; private set; }

        public Player CurrentPlayer { get; private set; }

        private int currentPlayerIndex; 
        public int DiceOne { get; private set; }
        public int DiceTwo { get; private set; }

        public GameEngine(List<Player> players, int selectedVictoryPoints)
        {
            this.players = players;
            VictoryPointsToWin = selectedVictoryPoints;

            tiles = BoardGenerator.GenerateBoard();
            (vertices, edges) = BoardGenerator.GenerateVerticesAndEdges(tiles);
            Debug.WriteLine($"Board generiert: {Tiles.Count} Tiles, {Vertices.Count} Vertices, {Edges.Count} Edges");


            ResourceSupply = new ResourceSupply();

            CurrentPhase = GamePhase.RollDice;

            // Random.Shared.Next erstellt eine random number zwischen 0 und dem Players.Count-1
            // Mit ElementAt wird der Spieler an dieser Stelle zurückgegeben
            //currentPlayer = Players.Values.ElementAt(Random.Shared.Next(Players.Count));
            currentPlayerIndex = Random.Shared.Next(Players.Count);
            CurrentPlayer = Players[currentPlayerIndex];
            DiceOne = 0;
            DiceTwo = 0;
        }

        public void RollDice()
        {
            if(CurrentPhase == GamePhase.RollDice)
            {
                int diceOne = Random.Shared.Next(1, 7);
                int diceTwo = Random.Shared.Next(1, 7);

                DiceOne = diceOne;
                DiceTwo = diceTwo;

                GiveResourcesCards();

                CurrentPhase = GamePhase.MainTurn;
                PhaseChanged?.Invoke();

                DiceRolled?.Invoke();
            }
        }

        private void GiveResourcesCards()
        {
            int rolledNumber = DiceOne + DiceTwo;
            List<HexTile> matchingTiles = Tiles
                .Where(tile => tile.Number == rolledNumber && !tile.HasRobber)
                .ToList();

            // Es wurde eine 7 gewürfelt. Da die Wüste keine Nummer hat,
            // gibt es auch keine matchingTiles
            if(matchingTiles.Count == 0)
            {
                return;
            }

            foreach (var tile in matchingTiles)
            {
                ResourceType resource = resourceAtTerrain[tile.Terrain];

                foreach (var player in Players)
                {
                    if (ResourceSupply.pickResources(resource, 1))
                    {
                        player.Resources[resource] += 1;
                        Debug.WriteLine($"{player.Name}: Hat 1x{resource} bekommen");
                    }
                }
            }

            ResourcesChanged?.Invoke();
        }

        public void EndTurn()
        {
            if(CurrentPhase != GamePhase.MainTurn)
            {
                return; 
            }

            currentPlayerIndex = (currentPlayerIndex + 1) % Players.Count;
            CurrentPlayer = Players[currentPlayerIndex];
            CurrentPhase = GamePhase.RollDice;
            PhaseChanged?.Invoke();
        }
    }
}
