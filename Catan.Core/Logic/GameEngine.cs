using Catan.Core.Enums;
using Catan.Core.Models;
using System.Diagnostics;
using System.Reflection;

namespace Catan.Core.Logic
{
    public class GameEngine
    {
        public event Action? ResourcesChanged;
        public event Action? DiceRolled;
        public event Action? EdgesUpdated;
        public event Action? VerticesUpdated;
        public event Action? PhaseChanged;
        private readonly List<Player> players;
        public IReadOnlyList<Player> Players => players;
        public Player Winner { get; private set; }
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
                                                                { TerrainType.Mountains, ResourceType.Ore }
                                                            };

        public GamePhase CurrentPhase { get; private set; }

        public Player CurrentPlayer { get; private set; }

        private int currentPlayerIndex; 
        public int DiceOne { get; private set; }
        public int DiceTwo { get; private set; }

        private readonly Queue<Player> playerOrderSetupPhase = new Queue<Player>();

        public GameEngine(List<Player> players, int selectedVictoryPoints)
        {
            this.players = players;
            VictoryPointsToWin = selectedVictoryPoints;

            tiles = BoardGenerator.GenerateBoard();
            (vertices, edges) = BoardGenerator.GenerateVerticesAndEdges(tiles);
            Debug.WriteLine($"Board generiert: {Tiles.Count} Tiles, {Vertices.Count} Vertices, {Edges.Count} Edges");

            ResourceSupply = new ResourceSupply();

            CurrentPhase = GamePhase.SetupSettlement;

            // Random.Shared.Next erstellt eine random number zwischen 0 und dem Players.Count-1
            // Mit ElementAt wird der Spieler an dieser Stelle zurückgegeben
            currentPlayerIndex = Random.Shared.Next(Players.Count);

            // Erstellen der Reihenfolge, wie die Spieler Siedlungen und Straßen 
            // am Anfang des Spiels setzen dürfen
            for (int i = 0; i < Players.Count; i++)
            {
                int index = (currentPlayerIndex + i) % Players.Count;
                playerOrderSetupPhase.Enqueue(Players[index]);
            }

            int startIndex = (Players.Count + currentPlayerIndex - 1);
            for (int i = startIndex; i >= currentPlayerIndex; i--)
            {
                int index = i % Players.Count;
                playerOrderSetupPhase.Enqueue(Players[index]);
            }

            CurrentPlayer = playerOrderSetupPhase.Dequeue();

            DiceOne = 0;
            DiceTwo = 0;
        }

        public void HandleVertexSelection(Vertex vertex)
        {
            if (!vertex.IsSelectable)
            {
                return;
            }

            if (CurrentPhase == GamePhase.SetupSettlement)
            {
                PlaceSetupBuilding(vertex);
            }
            else if (CurrentPhase == GamePhase.MainTurn)
            {
                if(vertex.Building == BuildingType.None)
                {
                    BuildSettlement(vertex);
                }
                else if (vertex.Building == BuildingType.Settlement)
                {
                    BuildCity(vertex);
                }
            }
        }

        private void PlaceSetupBuilding(Vertex vertex)
        {
            vertex.Owner = CurrentPlayer;
            vertex.Building = BuildingType.Settlement;
            CurrentPlayer.RemainingSettlements--;
            CurrentPlayer.VictoryPoints++;

            // Rohstoffkarten verteilen für zweite Settlement (Siedlung)
            if (playerOrderSetupPhase.Count < Players.Count)
            {
                foreach (var adjacentTile in vertex.AdjacentTiles)
                {
                    GiveResourceFromTile(adjacentTile, vertex);
                }
            }

            // Macht die Edges (Kanten) um den Vertex (Ecke) herum anklickbar
            // und sichtbar
            foreach (var edge in vertex.AdjacentEdges)
            {
                if (edge.Owner == null)
                {
                    edge.IsSelectable = true;
                }
            }

            DisableVertexSelection();

            // Ändern der GamePhase auf SetupRoad
            CurrentPhase = GamePhase.SetupRoad;
            PhaseChanged?.Invoke();
            ResourcesChanged?.Invoke();
        }

        /// <summary>
        /// Baut eine Siedlung an dem angeklickten Vertex (Ecke)
        /// Setzt den CurrentPlayer als Owner der Sieldung
        /// Setzt Building auf BuildingType.Settlement
        /// Reduziert die remainingSettlements um 1
        /// Erhöht die VictoryPoints um 1
        /// Zieht die Rohstoffe 1xWood, 1xBrick, 1xWool und 1xGrain vom CurrentPlayer ab
        /// Fügt diese Rohstoffe der Bank wieder hinzu
        /// </summary>
        /// <param name="vertex"></param>
        private void BuildSettlement(Vertex vertex)
        {
            if (!CanBuildSettlement() || vertex.Building != BuildingType.None) return;

            vertex.Owner = CurrentPlayer;
            vertex.Building = BuildingType.Settlement;
            CurrentPlayer.RemainingSettlements--;
            CurrentPlayer.VictoryPoints++;

            CurrentPlayer.Resources[ResourceType.Wood]--;
            CurrentPlayer.Resources[ResourceType.Brick]--;
            CurrentPlayer.Resources[ResourceType.Wool]--;
            CurrentPlayer.Resources[ResourceType.Grain]--;
            ResourceSupply.InsertResources(ResourceType.Wood, 1);
            ResourceSupply.InsertResources(ResourceType.Brick, 1);
            ResourceSupply.InsertResources(ResourceType.Wool, 1);
            ResourceSupply.InsertResources(ResourceType.Grain, 1);

            DisableVertexSelection();

            VerticesUpdated?.Invoke();
            ResourcesChanged?.Invoke();

            CheckForEnoughVictoryPointsToWin();
        }

        /// <summary>
        /// Baut eine City (Stadt) an dem angeklickten Vertex (Ecke)
        /// Setzt den CurrentPlayer als Owner der City (Stadt)
        /// Setzt Building auf BuildingType.City
        /// Reduziert die remainingCities um 1
        /// Erhöht die remainingSettlements um 1
        /// Erhöht die VictoryPoints um 1
        /// Zieht die Rohstoffe 3xOre und 2xGrain vom CurrentPlayer ab
        /// Fügt diese Rohstoffe der Bank wieder hinzu
        /// </summary>
        /// <param name="vertex"></param>
        private void BuildCity(Vertex vertex)
        {
            if (!CanBuildCity() || 
                vertex.Owner != CurrentPlayer ||
                vertex.Building != BuildingType.Settlement) return;

            vertex.Building = BuildingType.City;
            CurrentPlayer.RemainingCities--;
            CurrentPlayer.RemainingSettlements++;
            CurrentPlayer.VictoryPoints++;

            CurrentPlayer.Resources[ResourceType.Ore] -= 3;
            CurrentPlayer.Resources[ResourceType.Grain] -= 2;
            ResourceSupply.InsertResources(ResourceType.Ore, 3);
            ResourceSupply.InsertResources(ResourceType.Grain, 2);

            DisableVertexSelection();

            VerticesUpdated?.Invoke();
            ResourcesChanged?.Invoke();

            CheckForEnoughVictoryPointsToWin();
        }

        /// <summary>
        /// Alle Vertex (Ecken) auf dem Feld werden auf nicht mehr klickbar
        /// gesetzt. Dadurch wird die Visibility auch ggf. angepasst
        /// </summary>
        private void DisableVertexSelection()
        {
            foreach (var vertex in Vertices)
            {
                vertex.IsSelectable = false;
            }
        }


        public void HandleEdgeSelection(Edge edge)
        {
            if (!edge.IsSelectable)
            {
                return;
            }

            if (CurrentPhase == GamePhase.SetupRoad)
            {
                PlaceSetupRoad(edge);
            }
            else if (CurrentPhase == GamePhase.MainTurn)
            {
                BuildRoad(edge);
            }
        }

        /// <summary>
        /// Baut eine Straße an der angeklickten Edge (Kante)
        /// Setzt den CurrentPlayer als Owner der Straße
        /// Reduziert die remainingRoads um 1
        /// </summary>
        /// <param name="edge"></param>
        private void PlaceSetupRoad(Edge edge)
        {
            edge.Owner = CurrentPlayer;
            CurrentPlayer.RemainingRoads--;

            DisableEdgeSelection();

            // Überprüft, ob es noch einen Spieler gibt, der eine Siedlung oder
            // Straße setzen muss
            if (playerOrderSetupPhase.TryDequeue(out Player? nextPlayer))
            {
                CurrentPlayer = nextPlayer;

                // Alle freien Vertices (Ecken) auf dem Feld werden auf klickbar
                // gesetzt und wieder sichtbar gemacht
                foreach (var localVertex in Vertices)
                {
                    localVertex.IsSelectable = IsVertexFreeForSettlement(localVertex);
                }

                // Ändern der GamePhase auf SetupSettlement
                CurrentPhase = GamePhase.SetupSettlement;
            }
            else
            {
                CurrentPlayer = Players[currentPlayerIndex];
                CurrentPhase = GamePhase.RollDice;
            }

            PhaseChanged?.Invoke();
            ResourcesChanged?.Invoke();
        }

        /// <summary>
        /// Baut eine Straße an der angeklickten Edge (Kante)
        /// Setzt den CurrentPlayer als Owner der Straße
        /// Reduziert die remainingRoads um 1
        /// Zieht die Rohstoffe 1xWood und 1xBrick vom CurrentPlayer ab
        /// Fügt diese Rohstoffe der Bank wieder hinzu
        /// </summary>
        /// <param name="edge"></param>
        private void BuildRoad(Edge edge)
        {
            if (!CanBuildRoad()) return;

            edge.Owner = CurrentPlayer;
            CurrentPlayer.RemainingRoads--;

            CurrentPlayer.Resources[ResourceType.Wood]--;
            CurrentPlayer.Resources[ResourceType.Brick]--;
            ResourceSupply.InsertResources(ResourceType.Wood, 1);
            ResourceSupply.InsertResources(ResourceType.Brick, 1);

            DisableEdgeSelection();

            EdgesUpdated?.Invoke();
            ResourcesChanged?.Invoke();
        }

        /// <summary>
        /// Alle Edges (Kanten) auf dem Feld werden auf nicht mehr klickbar
        /// gesetzt. Dadurch wird die Visibility auch ggf. angepasst
        /// </summary>
        private void DisableEdgeSelection()
        {
            foreach (var edge in Edges)
            {
                edge.IsSelectable = false;
            }
        }

        public void RollDice()
        {
            if(CurrentPhase == GamePhase.RollDice)
            {
                int diceOne = Random.Shared.Next(1, 7);
                int diceTwo = Random.Shared.Next(1, 7);

                DiceOne = diceOne;
                DiceTwo = diceTwo;

                DistributeResourcesForRoll();

                CurrentPhase = GamePhase.MainTurn;

                PhaseChanged?.Invoke();
                DiceRolled?.Invoke();
            }
        }

        private void DistributeResourcesForRoll()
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

            // Läuft über jedes Tile, welches die passende Nummer hat
            foreach (var tile in matchingTiles)
            {
                foreach (var vertex in Vertices)
                {
                    // Überprüft, ob der Vertex (Ecke) das Tile enhält, welches
                    // die gewürfelte Zahl hat und gibt dem Spieler dessen 
                    // Settlement (Siedlung) oder City (Stadt) dort steht
                    // die Rohstoffkarten
                    if (vertex.AdjacentTiles.Contains(tile))
                    {
                       GiveResourceFromTile(tile, vertex);
                    }
                }
            }

            ResourcesChanged?.Invoke();
        }

        /// <summary>
        /// Gibt dem Spieler, der ein Settlement (Siedlung) oder eine City (Stadt)
        /// an diesem Feld hat, die jeweiligen Rohstoffkarten
        /// </summary>
        /// <param name="tile"></param>
        /// <param name="vertex"></param>
        private void GiveResourceFromTile(HexTile tile, Vertex vertex)
        {
            if (vertex.Owner == null) return;

            if (resourceAtTerrain.TryGetValue(tile.Terrain, out ResourceType resource))
            {
                int amountOfCardsToPick = vertex.Building == BuildingType.Settlement ? 1 :
                                      vertex.Building == BuildingType.City ? 2 : 0;

                if (ResourceSupply.PickResources(resource, amountOfCardsToPick))
                {
                    vertex.Owner.Resources[resource] += amountOfCardsToPick;
                    Debug.WriteLine($"{vertex.Owner.Name}: Hat {amountOfCardsToPick}x{resource} bekommen");
                }
            }
        }

        public bool CanBuildRoad()
        {
            if (CurrentPhase != GamePhase.MainTurn) return false;
            if (CurrentPlayer.RemainingRoads <= 0) return false;
            if (CurrentPlayer.Resources[ResourceType.Wood] < 1 || 
                CurrentPlayer.Resources[ResourceType.Brick] < 1) return false;

            return GetSelectableEdgesForCurrentPlayer().Count > 0;
        }

        public List<Edge> GetSelectableEdgesForCurrentPlayer()
        {
            List<Edge> selectableEdges = new List<Edge>();

            // Für jede Edge (Kante) wird überprüft, ob dort eine Straße
            // von dem CurrentPlayer gesetzt werden darf
            foreach (var edge in edges)
            {
                // Edge wurde bereits bebaut
                if (edge.Owner != null)
                {
                    continue;
                }

                // Überprüfung, ob diese Edge bebaut werden darf
                if (IsEdgeConnectedToRoadNetwork(edge.VertexA) ||
                    IsEdgeConnectedToRoadNetwork(edge.VertexB))
                {
                    selectableEdges.Add(edge);
                } 
            }

            return selectableEdges;
        }

        private bool IsEdgeConnectedToRoadNetwork(Vertex vertex)
        {
            // Eine freie Kante ist für den CurrentPlayer genau dann baubar,
            // wenn mindestens eine ihrere beiden Ecken (edge.VertexA oder
            // edge.VertexB) mit dem eigenen Netz verbunden ist

            // Die erste Bedingungen ist: Wenn ein Vertex (Ecke),
            // der an der Edge (Kante) angrenzt:
            // 1. eine eigene Siedlung hat
            if (vertex.Owner == CurrentPlayer)
            {
                return true;
            }

            // Oder 
            // 2. keine Siedlung/Stadt hat
            if (vertex.Owner == null)
            {
                // Eine Edge (Kante), die an dem Vertex (Ecke) angrenzt
                // 3. dem CurrentPlayer gehört
                foreach (var adjEdge in vertex.AdjacentEdges)
                {
                    if (adjEdge.Owner == CurrentPlayer)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Zeigt die Edges (Kanten), an denen Straßen gesetzt werden können
        /// visuell dar
        /// </summary>
        public void ShowSelectableRoads()
        {
            if (!CanBuildRoad())
            {
                return;
            }

            DisableVertexSelection();

            List<Edge> selectableEdges = GetSelectableEdgesForCurrentPlayer();
            foreach (var edge in selectableEdges)
            {
                edge.IsSelectable = true;
            }

            EdgesUpdated?.Invoke();
            VerticesUpdated?.Invoke();
        }

        public bool CanBuildSettlement()
        {
            if (CurrentPhase != GamePhase.MainTurn) return false;
            if (CurrentPlayer.RemainingSettlements <= 0) return false;
            if (CurrentPlayer.Resources[ResourceType.Wood] < 1 ||
                CurrentPlayer.Resources[ResourceType.Brick] < 1 ||
                CurrentPlayer.Resources[ResourceType.Wool] < 1 ||
                CurrentPlayer.Resources[ResourceType.Grain] < 1) return false;

            return GetSelectableSettlementVertices().Count > 0;
        }

        public List<Vertex> GetSelectableSettlementVertices()
        {
            List<Vertex> selectableVertices = new List<Vertex>();

            // Für jedes Vertex (Ecke) wird überprüft, ob dort ein Settlement (Siedlung)
            // von dem CurrentPlayer gesetzt werden darf
            foreach (var vertex in vertices)
            {
                // Vertex (Ecke) wurde bereits bebaut
                if (vertex.Owner != null)
                {
                    continue;
                }

                // Vertex hat keinen Vertex im direkten Nachbarfeld
                if (IsVertexFreeForSettlement(vertex))
                {
                    // Vertex hat in AdjacentEdge mindestens 1 Edge, die vom CurrentPlayer ist
                    foreach (var adjEdge in vertex.AdjacentEdges)
                    {
                        if (adjEdge.Owner == CurrentPlayer)
                        {
                            selectableVertices.Add(vertex);
                            break;
                        }
                    }
                }
            }

            return selectableVertices;
        }


        /// <summary>
        /// Determines whether a vertex is available for a building.
        /// </summary>
        /// <param name="vertex">The vertex to evaluate.</param>
        /// <returns><see langword="true"/> when the vertex and all of its adjacent vertices are unoccupied; otherwise, <see
        /// langword="false"/>.</returns>
        private bool IsVertexFreeForSettlement(Vertex vertex)
        {
            if (vertex.Owner != null)
            {
                return false;
            }

            bool isSelectable = true;

            foreach (var adjacentVertex in vertex.AdjacentVertices)
            {
                if (adjacentVertex.Owner != null)
                {
                    isSelectable = false;
                    break;
                }
            }

            return isSelectable;
        }


        /// <summary>
        /// Zeigt die Vertices (Ecken), an denen Settlements (Siedlungen) gesetzt werden können,
        /// visuell dar
        /// </summary>
        public void ShowSelectableSettlements()
        {
            if (!CanBuildSettlement())
            {
                return;
            }

            DisableEdgeSelection();
            DisableVertexSelection();

            List<Vertex> selectableVertices = GetSelectableSettlementVertices();
            foreach (var vertex in selectableVertices)
            {
                vertex.IsSelectable = true;
            }

            VerticesUpdated?.Invoke();
            EdgesUpdated?.Invoke();
        }

        public bool CanBuildCity()
        {
            if (CurrentPhase != GamePhase.MainTurn) return false;
            if (CurrentPlayer.RemainingCities <= 0) return false;
            if (CurrentPlayer.Resources[ResourceType.Ore] < 3 ||
                CurrentPlayer.Resources[ResourceType.Grain] < 2) return false;

            return GetSelectableCityVertices().Count > 0;
        }

        public List<Vertex> GetSelectableCityVertices()
        {
            List<Vertex> selectableVertices = new List<Vertex>();

            // Für jedes Vertex (Ecke) wird überprüft, ob dort eine City (Stadt)
            // von dem CurrentPlayer gesetzt werden darf
            foreach (var vertex in vertices)
            {
                // Vertex (Ecke) gehört nicht dem Spieler
                if (vertex.Owner != CurrentPlayer)
                {
                    continue;
                }

                // Vertex (Ecke) hat als BuildingType ein Settlement (Siedlung)
                if(vertex.Building == BuildingType.Settlement)
                {
                    selectableVertices.Add(vertex);
                }
            }

            return selectableVertices;
        }

        /// <summary>
        /// Zeigt die Vertices (Ecken), an denen Cities (Städte) gesetzt werden können,
        /// visuell dar
        /// </summary>
        public void ShowSelectableCities()
        {
            if (!CanBuildCity())
            {
                return;
            }

            DisableEdgeSelection();
            DisableVertexSelection();

            List<Vertex> selectableVertices = GetSelectableCityVertices();
            foreach (var vertex in selectableVertices)
            {
                vertex.IsSelectable = true;
            }

            VerticesUpdated?.Invoke();
            EdgesUpdated?.Invoke();
        }


        /// <summary>
        /// Beendet den Zug des CurrentPlayers
        /// </summary>
        public void EndTurn()
        {
            if(CurrentPhase != GamePhase.MainTurn)
            {
                return; 
            }

            DisableEdgeSelection();
            DisableVertexSelection();
            currentPlayerIndex = (currentPlayerIndex + 1) % Players.Count;
            CurrentPlayer = Players[currentPlayerIndex];
            CurrentPhase = GamePhase.RollDice;
            PhaseChanged?.Invoke();
        }

        private void CheckForEnoughVictoryPointsToWin()
        {
            if(CurrentPlayer.VictoryPoints >= VictoryPointsToWin)
            {
                CurrentPhase = GamePhase.GameOver;
                Winner = CurrentPlayer;
                PhaseChanged?.Invoke();

                Debug.WriteLine($"{CurrentPlayer.Name} hat gewonnen");
            }
        }
    }
}
