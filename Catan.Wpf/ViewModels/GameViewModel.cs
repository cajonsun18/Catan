using Catan.Core.Enums;
using Catan.Core.Logic;
using Catan.Core.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Numerics;

namespace Catan.Wpf.ViewModels
{
    public partial class GameViewModel : ObservableObject
    {
        public event Action? GameEnded;
        public event Action<GameEngine>? GameRestarted;

        public GameEngine GameEngine { get; set; }

        // Diese fünf dienen als Bindeglied zwischen dem Code aus Catan.Core und Catan.Wpf
        // Es sollte im Catan.Core kein Wpf Code vorhanden sein, wie z.B. ObservableProperty
        // Aus diesem Grund wurden die ViewModel Klassen (PlayerCardViewModel etc.)angelegt. 
        public ResourceSupplyViewModel ResourceSupply { get; set; }
        public List<PlayerCardViewModel> Players { get;} = [];
        public List<HexTileViewModel> Tiles { get;} = [];
        public List<VertexViewModel> Vertices { get; } = [];
        public List<EdgeViewModel> Edges { get; } = [];
        public ObservableCollection<GameOverPlayerViewModel> RankPlayers { get; } = [];

        public int VictoryPoints { get;}

        [ObservableProperty]
        private string currentPlayerName;

        [ObservableProperty]
        private PlayerColor currentPlayerColor;

        [ObservableProperty]
        private int currentNumberDiceOne;
        [ObservableProperty]
        private int currentNumberDiceTwo;

        [ObservableProperty]
        private string currentPhaseDescription = string.Empty;

        [ObservableProperty]
        private bool isGameOver;

        [ObservableProperty]
        private string winnerName;



        public GameViewModel(GameEngine gameEngine)
        {
            GameEngine = gameEngine;
            ResourceSupply = new ResourceSupplyViewModel(GameEngine.ResourceSupply);

            GameEngine.ResourcesChanged += RefreshResourceSupplyAndPlayerCards;
            GameEngine.DiceRolled += RefreshDiceNumbers;
            GameEngine.EdgesUpdated += RefreshEdges;
            GameEngine.VerticesUpdated += RefreshVertices;
            GameEngine.PhaseChanged += OnPhaseChanged;

            CurrentPlayerColor = GameEngine.CurrentPlayer.Color;
            CurrentPlayerName = GameEngine.CurrentPlayer.Name;
            SetPhaseDescription();
            VictoryPoints = GameEngine.VictoryPointsToWin;

            CreatePlayerCards();
            CreateBoard();
        }

        /// <summary>
        /// Es werden zu Beginn des Spiels alle PlayerCards anlegt
        /// welche den Namen, Siegespunkte, Resourcen und verbleibende
        /// Spielsteine darstellt
        /// </summary>
        private void CreatePlayerCards()
        {
            foreach (var player in GameEngine.Players)
            {
                Players.Add(new PlayerCardViewModel(player));
            }

            LogPlayers();
        }

        /// <summary>
        /// Erstellt das Spielfeld in der UI aus den einzelnen
        /// Tiles, Vertices und Edges aus der GameEngine
        /// </summary>
        private void CreateBoard()
        {
            foreach (var tile in GameEngine.Tiles)
            {
                Tiles.Add(new HexTileViewModel(tile));
            }

            foreach (var vertex in GameEngine.Vertices)
            {
                Vertices.Add(new VertexViewModel(vertex));
            }

            foreach (var edge in GameEngine.Edges)
            {
                Edges.Add(new EdgeViewModel(edge));
            }
        }

        [RelayCommand]
        private void VertexClicked(VertexViewModel vertexViewModel)
        {
            Debug.WriteLine("Ich habe auf ein Vertex geklickt");
            GameEngine.HandleVertexSelection(vertexViewModel.Vertex);
        }

        [RelayCommand]
        private void EdgeClicked(EdgeViewModel edgeViewModel)
        {
            Debug.WriteLine("Ich habe auf eine Edge geklickt");
            GameEngine.HandleEdgeSelection(edgeViewModel.Edge);
        }

        private void RefreshVertices()
        {
            foreach (var vertex in Vertices)
            {
                vertex.Refresh();
            }
        }

        private void RefreshEdges()
        {
            foreach (var edge in Edges)
            {
                edge.Refresh();
            }
        }

        private void RefreshBuildCommands()
        {
            BuildRoadCommand.NotifyCanExecuteChanged();
            BuildSettlementCommand.NotifyCanExecuteChanged();
            BuildCityCommand.NotifyCanExecuteChanged();
        }


        private bool CanRollDice() => GameEngine.CurrentPhase == GamePhase.RollDice;

        /// <summary>
        /// Es wurde auf den Button Würfeln geklickt. 
        /// Sofern es erlaubt ist zu würfeln, werden zwei neue Zahlen
        /// gewürfelt, die Zahlen der Würfel in der UI geupdated
        /// und allen Spielern die Resourcen ausgegeben
        /// </summary>
        [RelayCommand(CanExecute = nameof(CanRollDice))]
        private void RollDice()
        {
            GameEngine.RollDice();
        }


        private bool CanBuildRoad() => GameEngine.CanBuildRoad();
        /// <summary>
        /// Es wurde auf den Button Straße geklickt. 
        /// Sofern eine Straße gesetzt werden darf, werden alle
        /// möglichen Bauplätze visuell angezeigt
        /// </summary>
        [RelayCommand(CanExecute = nameof(CanBuildRoad))]
        private void BuildRoad()
        {
            GameEngine.ShowSelectableRoads();
        }

        private bool CanBuildSettlement() => GameEngine.CanBuildSettlement();
        /// <summary>
        /// Es wurde auf den Button Siedlung geklickt. 
        /// Sofern eine Siedlung gesetzt werden darf, werden alle
        /// möglichen Bauplätze visuell angezeigt
        /// </summary>
        [RelayCommand(CanExecute = nameof(CanBuildSettlement))]
        private void BuildSettlement()
        {
            GameEngine.ShowSelectableSettlements();
        }

        private bool CanBuildCity() => GameEngine.CanBuildCity();
        /// <summary>
        /// Es wurde auf den Button Stadt geklickt. 
        /// Sofern eine Stadt gesetzt werden darf, werden alle
        /// möglichen Bauplätze visuell angezeigt
        /// </summary>
        [RelayCommand(CanExecute = nameof(CanBuildCity))]
        private void BuildCity()
        {
            GameEngine.ShowSelectableCities();
        }


        private bool CanEndTurn() => GameEngine.CurrentPhase == GamePhase.MainTurn;
        /// <summary>
        /// Es wurde auf den Button Zug beenden geklickt
        /// Sofern es erlaubt ist den Zug zu beenden, wird der aktuelle Zug
        /// beendet und der Spieler ist an der Reihe
        /// </summary>

        [RelayCommand(CanExecute = nameof(CanEndTurn))]
        private void EndTurn()
        {
            GameEngine.EndTurn();
        }

        [RelayCommand]
        private void MainMenu()
        {
            GameEnded?.Invoke();
        }

        [RelayCommand]
        private void RestartGame()
        {
            List<Player> freshPlayers = GameEngine.Players
                                        .Select(p => new Player(p.Id, p.Name, p.Color))
                                        .ToList();

            GameEngine newEngine = new GameEngine(freshPlayers, GameEngine.VictoryPointsToWin);
            GameRestarted?.Invoke(newEngine);
        }

        /// <summary>
        /// Weist den einzelnen Würfeln ihre aktuelle Nummer zu
        /// </summary>
        private void RefreshDiceNumbers()
        {
            CurrentNumberDiceOne = GameEngine.DiceOne;
            CurrentNumberDiceTwo = GameEngine.DiceTwo;
        }

        /// <summary>
        /// Refreshed alle PlayerCardUserControls
        /// </summary>
        private void RefreshResourceSupplyAndPlayerCards()
        {
            ResourceSupply.Refresh();

            foreach (var player in Players)
            {
                player.Refresh();
            }

            RefreshBuildCommands();
        }

        /// <summary>
        /// Wird aufgerufen, sobald sich die GamePhase ändert
        /// Aktualisiert CurrentPhase für die UI und informiert die Commands über
        /// NotifyCanExecuteChanged, damit die Buttons über CanRollDice und CanEndTurn
        /// neu prüfen, ob sie aktiv sind.
        /// </summary>
        private void OnPhaseChanged()
        {
            CurrentPlayerName = GameEngine.CurrentPlayer.Name;
            CurrentPlayerColor = GameEngine.CurrentPlayer.Color;

            SetPhaseDescription();
            RefreshVertices();
            RefreshEdges();
            RefreshBuildCommands();
            RollDiceCommand.NotifyCanExecuteChanged();
            EndTurnCommand.NotifyCanExecuteChanged();

            if(GameEngine.CurrentPhase == GamePhase.GameOver)
            {
                CreateGameOverPlayerCards();
            }
        }

        /// <summary>
        /// Ändert den Beschreibungstext für die jeweilige GamePhase in der UI
        /// </summary>
        private void SetPhaseDescription()
        {
            switch (GameEngine.CurrentPhase)
            {
                case GamePhase.SetupSettlement:
                    CurrentPhaseDescription = "Gründungsphase: Setze eine Siedlung";
                    break;
                case GamePhase.SetupRoad:
                    CurrentPhaseDescription = "Gründungsphase: Setze eine Straße";
                    break;
                case GamePhase.RollDice:
                    CurrentPhaseDescription = "Zugbeginn: Würfeln";
                    break;
                case GamePhase.MainTurn:
                    CurrentPhaseDescription = "Hauptphase: Bauen, Handeln oder Zug beenden";
                    break;
                case GamePhase.MoveRobber:
                    CurrentPhaseDescription = "Eine 7 wurde gewürfelt: Versetze den Räuber";
                    break;
                case GamePhase.GameOver:
                    CurrentPhaseDescription = "Spiel beendet";
                    break;
                default:
                    CurrentPhaseDescription = string.Empty;
                    break;
            }
        }

        /// <summary>
        /// Wenn ein Spieler die VictoryPointsToWin erreicht oder übertroffen hat
        /// werden alle GameOverPlayerViewModels erstellt.
        /// </summary>
        private void CreateGameOverPlayerCards()
        {
            List<Player> playerInOrder = GameEngine.Players.OrderByDescending(player => player.VictoryPoints).ToList();

            for (int i = 0; i < playerInOrder.Count; i++)
            {
                RankPlayers.Add(new GameOverPlayerViewModel(i+1, playerInOrder[i]));
            }

            WinnerName = GameEngine.Winner.Name;
            IsGameOver = true;
        }

        private void LogPlayers()
        {
            Debug.WriteLine($"--- Spielerliste im GameView ({Players.Count} Einträge) ---");

            foreach (var player in Players)
            {
                Debug.WriteLine(player);
            }
        }
    }
}
