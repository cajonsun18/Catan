using Catan.Core.Enums;

namespace Catan.Core.Models
{
    public class Vertex
    {
        public int Id { get; }
        public int GridX { get; }
        public int GridY { get; }

        public Player? Owner { get; set; } = null;
        public BuildingType Building { get; set; }
        public List<HexTile> AdjacentTiles { get; } = [];
        public List<Vertex> AdjacentVertices { get; } = [];
        public List<Edge> AdjacentEdges { get; } = [];
        public bool IsSelectable { get; set; }

        public Vertex(int id, int gridX, int gridY)
        {
            Id = id;
            GridX = gridX;
            GridY = gridY;
            Building = BuildingType.None;
            IsSelectable = true;
        }
    }
}
