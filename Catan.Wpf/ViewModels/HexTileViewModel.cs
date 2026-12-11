
using Catan.Core.Enums;
using Catan.Core.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Catan.Wpf.ViewModels
{
    public partial class HexTileViewModel : ObservableObject
    {
        private readonly HexTile tile;
        public int? Number { get;}
        public TerrainType Terrain { get; }
        public int X { get; }
        public int Y { get; }
        public bool HasNumber { get; }
        public bool IsHighProbability { get; }

        // Nur hasRobber muss ein ObservableProperty sein,
        // weil sich nur diese Variable während der Laufzeit ändert
        [ObservableProperty]
        private bool hasRobber;

        public HexTileViewModel(HexTile tile)
        {
            this.tile = tile;

            Number = tile.Number;
            Terrain = tile.Terrain;
            HasRobber = tile.HasRobber;
            HasNumber = Number.HasValue;
            IsHighProbability = Number is 6 or 8;

            // Berechnung setzt sich wie folgt zusammen
            // - Warum tile.R / 2.0? Jede Reihe ist um ein halbes Hexagon versetzt, damit die Waben ineinandergreifen.
            // int mittelpunktX = 350 + (tile.Q + tile.R / 2.0) * 104; --> Das ist dasselbe wie folgendes nur umgestellt
            // int mittelpunktX = 350 + tile.Q * 104 + tile.R * 52;
            int mittelpunktX = 350 + (2 * tile.Q + tile.R) * 52;


            // - Warum * 90 statt * 120? Weil die oberen und unteren Spitzen der Sechsecke um 30px überlappen (120 × 0,75 = 90)
            // int mittelpunktY = 310 + tile.R * 90;
            // --> Gleichung umgestellt, damit leichter verständlich für die Berechnung in BoardGenerator -> GenerateVertecesAndEdges
            int mittelpunktY = 310 + 3 * tile.R * 30;

            // - Warum - 52 und - 60? Verschiebt von der Mitte des Hexagons auf seine linke obere Ecke (Canvas.Left / Canvas.Top)
            // Ein Tile ist 104 in X und 120 in Y groß. Heiißt 104/2 = 52 und 120/2 = 60
            X = mittelpunktX - 52;
            Y = mittelpunktY - 60;
        }
    }
}
