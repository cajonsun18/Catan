using Catan.Core.Enums;
using Catan.Core.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Catan.Wpf.ViewModels
{
    public partial class VertexViewModel : ObservableObject
    {
        private readonly Vertex vertex;
        public int X { get; }
        public int Y { get; }

        [ObservableProperty]
        private bool hasOwner;

        [ObservableProperty]
        private PlayerColor? color;

        public VertexViewModel(Vertex vertex)
        {
            this.vertex = vertex;
            X = 350 + vertex.GridX * 52 -10;
            Y = 310 + vertex.GridY * 30 -10;
            hasOwner = vertex.Owner != null;
            color = vertex.Owner != null ? vertex.Owner.Color : null;
        }
    }
}
