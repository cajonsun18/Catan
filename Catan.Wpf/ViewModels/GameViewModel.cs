using Catan.Core.Enums;
using Catan.Core.Logic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Diagnostics;

namespace Catan.Wpf.ViewModels
{
    public partial class GameViewModel : ObservableObject
    {
        public GameEngine GameEngine { get; set; }

        // Diese drei dienen als Bindeglied zwischen dem Code aus Catan.Core und Catan.Wpf
        // Es sollte im Catan.Core kein Wpf Code vorhanden sein, wie z.B. ObservableProperty
        // Aus diesem Grund wurden die ViewModel Klassen (PlayerCardViewModel etc.)angelegt. 
        public ResourceSupplyViewModel ResourceSupply { get; set; }
        public List<PlayerCardViewModel> Players { get;} = [];
        public List<HexTileViewModel> Tiles { get;} = [];
        public List<VertexViewModel> Vertices { get; } = [];
        public List<EdgeViewModel> Edges { get; } = [];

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



        public GameViewModel(GameEngine gameEngine)
        {
            GameEngine = gameEngine;
            ResourceSupply = new ResourceSupplyViewModel(GameEngine.ResourceSupply);

            GameEngine.ResourcesChanged += RefreshResourceSupplyAndPlayerCards;
            GameEngine.DiceRolled += RefreshDiceNumber;
            GameEngine.PhaseChanged += OnPhaseChanged;

            CurrentPlayerColor = GameEngine.CurrentPlayer.Color;
            CurrentPlayerName = GameEngine.CurrentPlayer.Name;
            SetPhaseDescription();
            VictoryPoints = GameEngine.VictoryPointsToWin;

            UpdatePlayerCount();
            CreateBoard();
        }

        /// <summary>
        /// Es werden zu Beginn des Spiels alle PlayerCards anlegt
        /// welche den Namen, Siegespunkte, Resourcen und verbleibende
        /// Spielsteine darstellt
        /// </summary>
        private void UpdatePlayerCount()
        {
            foreach (var player in GameEngine.Players)
            {
                Players.Add(new PlayerCardViewModel(player));
            }

            DisplayPlayers();
        }

        /// <summary>
        /// Erstellt das Spielfeld in der UI aus den einzelnen
        /// Tiles aus der GameEngine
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

        /// <summary>
        /// Weist den einzelnen Würfeln ihre aktuelle Nummer zu
        /// </summary>
        private void RefreshDiceNumber()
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
            RollDiceCommand.NotifyCanExecuteChanged();
            EndTurnCommand.NotifyCanExecuteChanged();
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
