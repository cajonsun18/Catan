using Catan.Core.Enums;
using Catan.Core.Models;

namespace Catan.Core.Logic
{
    public class BoardGenerator
    {
        private static readonly TerrainType[] terrains = new TerrainType[] 
                                                { 
                                                    TerrainType.Forest, TerrainType.Forest, TerrainType.Forest, TerrainType.Forest,
                                                    TerrainType.Hills, TerrainType.Hills, TerrainType.Hills,
                                                    TerrainType.Pasture, TerrainType.Pasture, TerrainType.Pasture, TerrainType.Pasture,
                                                    TerrainType.Fields, TerrainType.Fields, TerrainType.Fields, TerrainType.Fields,
                                                    TerrainType.Mountains, TerrainType.Mountains, TerrainType.Mountains,
                                                    TerrainType.Desert
                                                };
        private static readonly int[] numbers = [2, 3, 3, 4, 4, 5, 5, 6, 6, 8, 8, 9, 9, 10, 10, 11, 11, 12];

        private static readonly (int dx, int dy)[] cornerOffsets =
                                        [
                                            (0, -2),   // 0: Obere Spitze
                                            (1, -1),   // 1: Oben rechts
                                            (1, 1),    // 2: Unten rechts
                                            (0, 2),    // 3: Untere Spitze
                                            (-1, 1),   // 4: Unten links
                                            (-1, -1)   // 5: Oben links
                                        ];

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

        public static (List<Vertex>, List<Edge>) GenerateVerticesAndEdges(List<HexTile> tiles)
        {
            Dictionary<(int x, int y), Vertex> vertexDict = new Dictionary<(int x, int y), Vertex>();
            Dictionary<(int x, int y), Edge> edgeDict = new Dictionary<(int x, int y), Edge>();

            // Es wird über jedes Tile gegangen, um die Vertices (Ecken) und Edges (Kanten) zu erstellen
            foreach (var tile in tiles)
            {
                // Berechnung des Mittelpunkts des jeweiligen Tiles
                int centerX = 2 * tile.Q + tile.R;
                int centerY = 3 * tile.R;

                Vertex[] tileVerteces = new Vertex[6];

                // Erstellen aller Vertices (Ecken) des Tiles
                for (int i = 0; i < 6; i++)
                {
                    int gridX = centerX + cornerOffsets[i].dx;
                    int gridY = centerY + cornerOffsets[i].dy;
                    var key = (gridX, gridY);

                    // Überprüft, ob es bereits ein Vertex (Ecke) an dieser Stelle gibt. 
                    // Da gridX und gridY Ganzzahlen sind, kann diese Überprüfung gemacht werden
                    // Wenn es diese Ecke noch nicht gibt, wird sie hinzugefügt
                    if(!vertexDict.TryGetValue(key, out Vertex? vertex))
                    {
                        vertexDict[key] = new Vertex(vertexDict.Count, gridX, gridY);
                    }

                    // Speichert den erstellten Vertex in dem Dictionary ab
                    vertexDict[key].AdjacentTiles.Add(tile);
                    tileVerteces[i] = vertexDict[key];
                }

                // Erstellen aller Edges (Kanten) des Tiles
                for (int i = 0; i < 6; i++)
                {
                    // Abspeichern der beiden Vertices (Ecken) zwischen denen die Edge (Kante) ist
                    Vertex vertexA = tileVerteces[i];
                    Vertex vertexB = tileVerteces[(i + 1) % 6];

                    // Reihenfolge normieren: (3, 7) und (7, 3) ergeben denselben Schlüssel (3, 7)
                    int lowerId = Math.Min(vertexA.Id, vertexB.Id);
                    int higherId = Math.Max(vertexA.Id, vertexB.Id);

                    var key = (lowerId, higherId);

                    // Überprüft, ob es bereits eine Edge (Kante) an dieser Stelle gibt. 
                    // Wenn es diese Ecke noch nicht gibt, wird sie hinzugefügt
                    if (!edgeDict.ContainsKey(key))
                    {
                        // Vertexreihenfolge normieren. Der Vertex mit der niedrigeren Id ist immer der Erste
                        var (lower, higher) = vertexA.Id < vertexB.Id
                                                ? (vertexA, vertexB)
                                                : (vertexB, vertexA);
                        
                        // Erstellen der neue Edge und Abspeichern im Dictionary
                        Edge edge = new Edge(edgeDict.Count, lower, higher);
                        edgeDict[key] = edge;

                        // Nachbarschaften auf beiden Vertices (Ecken) eintragen:
                        vertexA.AdjacentEdges.Add(edge);
                        vertexB.AdjacentEdges.Add(edge);
                        vertexA.AdjacentVertices.Add(vertexB);
                        vertexB.AdjacentVertices.Add(vertexA);
                    }
                }
            }

            return (vertexDict.Values.ToList(), edgeDict.Values.ToList());
        }
    }
}
