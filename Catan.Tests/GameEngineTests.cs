using Catan.Core.Enums;
using Catan.Core.Logic;
using Catan.Core.Models;

namespace Catan.Tests
{
    public class GameEngineTests
    {
        private GameEngine gameEngine = null!;
        private int victoryPoints = 10;

        private void PlaceValidSetupTurn()
        {
            Vertex vertex = gameEngine.Vertices.First(v => v.IsSelectable);
            gameEngine.HandleVertexSelection(vertex);

            Edge edge = gameEngine.Edges.First(e => e.IsSelectable);
            gameEngine.HandleEdgeSelection(edge);
        }

        [SetUp]
        public void Setup()
        {
            // Wird vor JEDEM einzelnen Test automatisch neu ausgeführt.
            // So startet jeder Test garantiert mit einer frischen GameEngine
            List<Player> player = new List<Player>();

            player.Add(new Player(0, "Alice", PlayerColor.Blue));
            player.Add(new Player(1, "Bob", PlayerColor.Orange));
            player.Add(new Player(2, "Helga", PlayerColor.Red));

            gameEngine = new GameEngine(player, victoryPoints);
        }

        [Test]
        public void Constructor_StartsInSetupSettlementPhase()
        {
            // Assert
            Assert.That(gameEngine.CurrentPhase, Is.EqualTo(GamePhase.SetupSettlement));
        }

        [Test]
        public void Constructor_CurrentPlayerIsAValidPlayer()
        {
            // Assert
            Assert.That(gameEngine.Players, Does.Contain(gameEngine.CurrentPlayer));
        }

        [Test]
        public void Constructor_StartsWithAllVerticesSelectable()
        {
            // Assert
            int verticesWithSelectableFalse = gameEngine.Vertices.Count(vertex => !vertex.IsSelectable);
            
            Assert.That(verticesWithSelectableFalse, Is.EqualTo(0));
        }

        [Test]
        public void Constructor_StartsWithAllEdgesNotSelectable()
        {
            // Assert
            int edgesWithSelectableTrue = gameEngine.Edges.Count(edge => edge.IsSelectable);
            
            Assert.That(edgesWithSelectableTrue, Is.EqualTo(0));
        }

        [Test]
        public void Constructor_StartsWithZeroForBothDice()
        {
            // Assert
            Assert.That(gameEngine.DiceOne, Is.EqualTo(0));
            Assert.That(gameEngine.DiceTwo, Is.EqualTo(0));
        }

        [Test]
        public void Constructor_StartsWithSetUpVictoryPoints()
        {
            // Assert
            Assert.That(gameEngine.VictoryPointsToWin, Is.EqualTo(victoryPoints));
        }

        [Test]
        public void HandleVertexSelection_InSetupSettlement_PlacesSettlementAndSwitchesToSetupRoad()
        {
            // Arrange
            Vertex vertex = gameEngine.Vertices[3];
            Player startPlayer = gameEngine.CurrentPlayer;

            // Act
            gameEngine.HandleVertexSelection(vertex);

            // Assert
            Assert.That(vertex.Owner, Is.EqualTo(startPlayer));
            Assert.That(vertex.Building, Is.EqualTo(BuildingType.Settlement));
            Assert.That(startPlayer.RemainingSettlements, Is.EqualTo(4));
            Assert.That(startPlayer.VictoryPoints, Is.EqualTo(1));
            Assert.That(gameEngine.CurrentPhase, Is.EqualTo(GamePhase.SetupRoad));
            Assert.That(gameEngine.Vertices.All(vertex => vertex.IsSelectable == false), Is.True);
            // nur die AdjacentEdges dieser Ecke sind IsSelectable == true

            var selectableEdges = gameEngine.Edges.Where(edge => edge.IsSelectable);
            Assert.That(selectableEdges, Is.EquivalentTo(vertex.AdjacentEdges));
        }

        [Test]
        public void HandleVertexSelection_FirstSettlement_GivesNoStartingResources()
        {
            // Arrange
            Vertex vertex = gameEngine.Vertices[3];
            Player startPlayer = gameEngine.CurrentPlayer;

            // Act
            gameEngine.HandleVertexSelection(vertex);

            // Assert
            Assert.That(startPlayer.Resources.Values.Sum(), Is.EqualTo(0));
        }

        [Test]
        public void HandleEdgeSelection_InSetupRoad_PlacesRoadAndEnforcesDistanceRule()
        {
            // Arrange
            Vertex vertex = gameEngine.Vertices[3];
            Player startPlayer = gameEngine.CurrentPlayer;
            gameEngine.HandleVertexSelection(vertex);
            Edge edge = vertex.AdjacentEdges[0];

            // Act
            gameEngine.HandleEdgeSelection(edge);

            // Assert
            Assert.That(vertex.IsSelectable, Is.False);
            Assert.That(edge.Owner, Is.EqualTo(startPlayer));
            Assert.That(startPlayer.RemainingRoads, Is.EqualTo(14));
            Assert.That(gameEngine.Edges.All(edge => edge.IsSelectable == false), Is.True);
            Assert.That(gameEngine.CurrentPhase, Is.EqualTo(GamePhase.SetupSettlement));
            Assert.That(gameEngine.CurrentPlayer, Is.Not.EqualTo(startPlayer));
            Assert.That(vertex.AdjacentVertices.All(vertex => vertex.IsSelectable == false), Is.True);
        }

        [Test]
        public void HandleVertexSelection_WhenVertexNotSelectable_DoesNothing()
        {
            // Arrange
            Vertex vertex = gameEngine.Vertices[3];
            gameEngine.HandleVertexSelection(vertex);
            Vertex secondVertex = gameEngine.Vertices[5];

            // Act
            gameEngine.HandleVertexSelection(secondVertex);

            // Assert
            Assert.That(secondVertex.Owner, Is.Null);
            Assert.That(gameEngine.CurrentPhase, Is.EqualTo(GamePhase.SetupRoad));
        }

        [Test]
        public void HandleEdgeSelection_WhenEdgeNotSelectable_DoesNothing()
        {
            // Arrange
            Edge edge = gameEngine.Edges[3];

            // Act
            gameEngine.HandleEdgeSelection(edge);

            // Assert
            Assert.That(edge.Owner, Is.Null);
            Assert.That(gameEngine.CurrentPhase, Is.EqualTo(GamePhase.SetupSettlement));
        }

        [Test]
        public void SetupPhase_FollowsSnakeOrderAndTransitionsToRollDice()
        {
            // Arrange
            Player startPlayer = gameEngine.CurrentPlayer;
            List<Player> turnOrder = new List<Player>();

            // Act
            for (int i = 0; i < 6; i++)
            {
                turnOrder.Add(gameEngine.CurrentPlayer);
                PlaceValidSetupTurn();
            }

            // Assert
            Assert.That(turnOrder[0], Is.EqualTo(turnOrder[5]));
            Assert.That(turnOrder[1], Is.EqualTo(turnOrder[4]));
            Assert.That(turnOrder[2], Is.EqualTo(turnOrder[3]));
            Assert.That(turnOrder.Distinct().Count(), Is.EqualTo(3));
            Assert.That(gameEngine.CurrentPhase, Is.EqualTo(GamePhase.RollDice));
            Assert.That(gameEngine.CurrentPlayer, Is.EqualTo(startPlayer));
        }

        [Test]
        public void HandleVertexSelection_SecondSettlement_GivesResourcesForAdjacentNonDesertTiles()
        {
            // Arrange
            for (int i = 0; i < 3; i++)
            {
                PlaceValidSetupTurn();
            }

            Vertex vertex = gameEngine.Vertices.First(v => v.IsSelectable);
            Player currentPlayer = gameEngine.CurrentPlayer;

            // Act
            gameEngine.HandleVertexSelection(vertex);

            // Assert
            int tilesWithResources = vertex.AdjacentTiles.Count(t => t.Terrain != TerrainType.Desert);

            Assert.That(currentPlayer.Resources.Values.Sum(), Is.EqualTo(tilesWithResources));
        }

        [Test]
        public void RollDice_InRollDicePhase_SetsDiceBetween1And6AndSwitchesToMainTurn()
        {
            // Arrange
            for (int i = 0; i < 6; i++)
            {
                PlaceValidSetupTurn();
            }

            // Act
            gameEngine.RollDice();

            // Assert
            Assert.That(gameEngine.DiceOne, Is.InRange(1, 6));
            Assert.That(gameEngine.DiceTwo, Is.InRange(1, 6));
            Assert.That(gameEngine.CurrentPhase, Is.EqualTo(GamePhase.MainTurn));
        }

        [Test]
        public void EndTurn_InMainTurn_AdvancesToNextPlayerAndSwitchesToRollDice()
        {
            // Arrange
            for (int i = 0; i < 6; i++)
            {
                PlaceValidSetupTurn();
            }

            Player previousPlayer = gameEngine.CurrentPlayer;
            gameEngine.RollDice();

            // Act
            gameEngine.EndTurn();

            // Assert
            Assert.That(gameEngine.CurrentPhase, Is.EqualTo(GamePhase.RollDice));
            Assert.That(gameEngine.CurrentPlayer, Is.Not.EqualTo(previousPlayer));
        }
    }
}
