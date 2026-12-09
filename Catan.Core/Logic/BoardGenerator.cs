using Catan.Core.Enums;
using Catan.Core.Models;

namespace Catan.Core.Logic
{
    public class BoardGenerator
    {
        private static TerrainType[] terrains = new TerrainType[] 
                                                { 
                                                    TerrainType.Forest, TerrainType.Forest, TerrainType.Forest, TerrainType.Forest,
                                                    TerrainType.Hills, TerrainType.Hills, TerrainType.Hills,
                                                    TerrainType.Pasture, TerrainType.Pasture, TerrainType.Pasture, TerrainType.Pasture,
                                                    TerrainType.Fields, TerrainType.Fields, TerrainType.Fields, TerrainType.Fields,
                                                    TerrainType.Mountains, TerrainType.Mountains, TerrainType.Mountains,
                                                    TerrainType.Desert
                                                };
        private static int[] numbers = [2, 3, 3, 4, 4, 5, 5, 6, 6, 8, 8, 9, 9, 10, 10, 11, 11, 12];

        /// <summary>
        /// Generiert ein zufälliges Spielfeld aus unterschiedlichen Terrains und Nummer
        /// </summary>
        /// <returns></returns>
        public static List<HexTile> GenerateBoard()
        {
            List<HexTile> hexTiles = new List<HexTile>();

            // Mischt die Terrains und Numbers
            Random.Shared.Shuffle(terrains);
            Random.Shared.Shuffle(numbers);

            // Erstellt eine Queue (Stapel) der Arrays, damit man diese wie im 
            // echten Spiel einfach von oben herunternimmt
            Queue<TerrainType> terrainsQueue = new Queue<TerrainType>(terrains);
            Queue<int> numbersQueue = new Queue<int>(numbers);

            // Schleife über das Spielfeld mit Hexagons
            // r = Reihen; q = Spalte in der jeweiligen Reihe
            for (int r = -2; r <= 2; r++)
            {
                for (int q = -2; q <= 2; q++)
                {
                    // Dieser Vergleich ist notwendig, damit in der ersten Reihe nur 3 Felder,
                    // dann in 4, 5, 4 und zum Ende wieder 3 Felder vorhanden sind
                    if(Math.Abs(q+r) <= 2)
                    {
                        HexTile hexTile;

                        // Überprüft, ob es sich um die Wüste handelt. Diese hat keine Nummer aber den Räuber
                        // Alle anderen Felder bekommen eine Nummer und haben nicht den Räuber
                        if (terrainsQueue.Peek() is TerrainType.Desert)
                        {
                            hexTile = new HexTile(q, r, terrainsQueue.Dequeue(), null, true);
                        }
                        else
                        {
                            hexTile = new HexTile(q, r, terrainsQueue.Dequeue(), numbersQueue.Dequeue(), false);
                        }

                        hexTiles.Add(hexTile);
                    }
                }
            }

            return hexTiles;
        }
    }
}
