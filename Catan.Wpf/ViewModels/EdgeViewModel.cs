using Catan.Core.Enums;
using Catan.Core.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Catan.Wpf.ViewModels
{
    public partial class EdgeViewModel : ObservableObject
    {
        private readonly Edge edge;
        public double X1 { get; }
        public double Y1 { get; }
        public double X2 { get; }
        public double Y2 { get; }

        [ObservableProperty]
        private bool hasOwner;

        [ObservableProperty]
        private PlayerColor? color;

        public EdgeViewModel(Edge edge)
        {
            this.edge = edge;
            int ax = 350 + edge.VertexA.GridX * 52;
            int ay = 310 + edge.VertexA.GridY * 30;
            int bx = 350 + edge.VertexB.GridX * 52;
            int by = 310 + edge.VertexB.GridY * 30;

            // Beide Enden um 25 % Richtung Mitte einrücken
            double inset = 0.3;
            X1 = ax + (bx - ax) * inset;
            Y1 = ay + (by - ay) * inset;
            X2 = bx - (bx - ax) * inset;
            Y2 = by - (by - ay) * inset;
        }
    }
}
