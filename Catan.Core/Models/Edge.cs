
using Catan.Core.Enums;

namespace Catan.Core.Models
{
    public class Edge
    {
        public int Id { get; }
        public Vertex VertexA { get; }
        public Vertex VertexB { get; }
        public Player? Owner { get; set; } = null;
        public bool IsSelectable { get; set; }

        public Edge(int id, Vertex vertexA, Vertex vertexB)
        {
            Id = id;
            VertexA = vertexA;
            VertexB = vertexB;
            IsSelectable = false;
        }
    }
}
