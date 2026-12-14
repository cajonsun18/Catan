using Catan.Core.Enums;
using Catan.Core.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Catan.Wpf.ViewModels
{
    public partial class EdgeViewModel : ObservableObject
    {
        public Edge Edge { get; }
        public double X1 { get; }
        public double Y1 { get; }
        public double X2 { get; }
        public double Y2 { get; }

        // Informiert das UI automatisch auch über eine Änderung von IsVisible,
        // da die Sichtbarkeit von HasOwner und IsSelectable abhängt.
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsVisible))]
        private bool hasOwner;

        [ObservableProperty]
        private PlayerColor? color;

        // Informiert das UI automatisch auch über eine Änderung von IsVisible,
        // da die Sichtbarkeit von HasOwner und IsSelectable abhängt.
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsVisible))]
        private bool isSelectable;

        public bool IsVisible => HasOwner || IsSelectable;

        public EdgeViewModel(Edge edge)
        {
            Edge = edge;
            int ax = 350 + edge.VertexA.GridX * 52;
            int ay = 310 + edge.VertexA.GridY * 30;
            int bx = 350 + edge.VertexB.GridX * 52;
            int by = 310 + edge.VertexB.GridY * 30;

            // Beide Enden um 30 % Richtung Mitte einrücken
            double inset = 0.3;
            X1 = ax + (bx - ax) * inset;
            Y1 = ay + (by - ay) * inset;
            X2 = bx - (bx - ax) * inset;
            Y2 = by - (by - ay) * inset;

            IsSelectable = false;
        }

        public void Refresh()
        {
            IsSelectable = Edge.IsSelectable;
            HasOwner = Edge.Owner != null;
            Color = Edge.Owner?.Color;
        }
    }
}
