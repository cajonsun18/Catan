using Catan.Core.Enums;
using Catan.Core.Logic;
using Catan.Core.Models;

namespace Catan.Tests
{
    public class BoardGeneratorTests
    {
        [Test]
        public void GenerateBoard_Returns19HexTiles()
        {
            // Act
            List<HexTile> hexTiles = BoardGenerator.GenerateBoard();

            // Assert: Es müssen genau 19 HexTiles erstellt worden sein
            Assert.That(hexTiles.Count, Is.EqualTo(19));
        }

        [Test]
        public void GenerateBoard_HasOneDesertTileWithRobberAndNoNumber()
        {
            // Act
            List<HexTile> hexTiles = BoardGenerator.GenerateBoard();

            // Assert
            List<HexTile> tiles = hexTiles.FindAll(tile => tile.Terrain == TerrainType.Desert);
            int desertTileAmount = tiles.Count;

            Assert.That(desertTileAmount, Is.EqualTo(1));
            Assert.That(tiles[0].Number, Is.Null);
            Assert.That(tiles[0].HasRobber, Is.True);
        }

        [Test]
        public void GenerateBoard_Has18TilesWithNumberAndNoRobber()
        {
            // Act
            List<HexTile> hexTiles = BoardGenerator.GenerateBoard();

            // Assert
            List<HexTile> tiles = hexTiles.FindAll(tile => tile.Terrain != TerrainType.Desert);
            int resourceTileAmount = tiles.Count;

            Assert.That(resourceTileAmount, Is.EqualTo(18));

            foreach (var tile in tiles)
            {
                Assert.That(tile.Number, Is.Not.Null);
                Assert.That(tile.HasRobber, Is.False);          
            }
        }

        [TestCase(TerrainType.Forest, 4)]
        [TestCase(TerrainType.Hills, 3)]
        [TestCase(TerrainType.Pasture, 4)]
        [TestCase(TerrainType.Fields, 4)]
        [TestCase(TerrainType.Mountains, 3)]
        [TestCase(TerrainType.Desert, 1)]
        public void GenerateBoard_HasExpectedCountForEachTerrainType(TerrainType terrainType, int amount)
        {
            // Act
            List<HexTile> hexTiles = BoardGenerator.GenerateBoard();

            // Assert
            List<HexTile> tiles = hexTiles.FindAll(tile => tile.Terrain == terrainType);
            int tileAmount = tiles.Count;

            Assert.That(tileAmount, Is.EqualTo(amount));
        }

        [Test]
        public void GenerateBoard_Has18NumberChipsWithSpecificNumbers()
        {
            // Arrange
            List<int> numbers = new List<int>();
            int[] expectedNumbers = [2, 3, 3, 4, 4, 5, 5, 6, 6, 8, 8, 9, 9, 10, 10, 11, 11, 12];

            // Act
            List<HexTile> hexTiles = BoardGenerator.GenerateBoard();

            // Assert
            foreach (var tile in hexTiles)
            {
                if (tile.Number is int number)
                {
                    numbers.Add(number);
                }
            }

            Assert.That(numbers.Count, Is.EqualTo(18));
            Assert.That(numbers, Is.EquivalentTo(expectedNumbers));
        }

        [Test]
        public void GenerateVerticesAndEdges_Returns54VerticesAnd72Edges()
        {
            // Arrange
            List<HexTile> hexTiles = BoardGenerator.GenerateBoard();

            // Act
            var (vertices, edges) = BoardGenerator.GenerateVerticesAndEdges(hexTiles);

            // Assert
            Assert.That(vertices.Count, Is.EqualTo(54));
            Assert.That(edges.Count, Is.EqualTo(72));
        }

        [Test]
        public void GenerateVerticesAndEdges_AllVerticesHaveUniquePositions()
        {
            // Arrange
            List<HexTile> hexTiles = BoardGenerator.GenerateBoard();
            
            // Act
            var (vertices, edges) = BoardGenerator.GenerateVerticesAndEdges(hexTiles);

            // Assert
            int uniquePositionCount = vertices
                .Select(v => (v.GridX, v.GridY))
                .Distinct()
                .Count();

            Assert.That(uniquePositionCount, Is.EqualTo(vertices.Count));
        }

        [Test]
        public void GenerateVerticesAndEdges_EachVertexHasValidNeighborCounts()
        {
            // Arrange
            List<HexTile> hexTiles = BoardGenerator.GenerateBoard();

            // Act
            var (vertices, edges) = BoardGenerator.GenerateVerticesAndEdges(hexTiles);

            // Assert
            foreach (var vertex in vertices)
            {
                Assert.That(vertex.AdjacentTiles.Count, Is.InRange(1, 3));
                Assert.That(vertex.AdjacentVertices.Count, Is.InRange(2, 3));
                Assert.That(vertex.AdjacentEdges.Count, Is.InRange(2, 3));
            }
        }

        [Test]
        public void GenerateVerticesAndEdges_AdjacentVerticesAreSymmetric()
        {
            // Arrange
            List<HexTile> hexTiles = BoardGenerator.GenerateBoard();

            // Act
            var (vertices, edges) = BoardGenerator.GenerateVerticesAndEdges(hexTiles);

            // Assert
            foreach (var vertex in vertices)
            {
                foreach (var neighbor in vertex.AdjacentVertices)
                {
                    Assert.That(neighbor.AdjacentVertices, Does.Contain(vertex));
                }
            }
        }
    }
}
