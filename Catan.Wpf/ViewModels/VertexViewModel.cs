using Catan.Core.Enums;
using Catan.Core.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Catan.Wpf.ViewModels
{
    public partial class VertexViewModel : ObservableObject
    {
        public Vertex Vertex { get; }
        public int X { get; }
        public int Y { get; }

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

        [ObservableProperty] 
        private BuildingType building;

        // Berechnete Property (braucht kein [ObservableProperty]):
        // WPF wird automatisch über [NotifyPropertyChangedFor] auf hasOwner und isSelectable benachrichtigt.
        public bool IsVisible => HasOwner || IsSelectable;

        public VertexViewModel(Vertex vertex)
        {
            Vertex = vertex;
            X = 350 + vertex.GridX * 52 -10;
            Y = 310 + vertex.GridY * 30 -10;
            hasOwner = vertex.Owner != null;
            color = vertex.Owner != null ? vertex.Owner.Color : null;
            isSelectable = vertex.IsSelectable;
            building = vertex.Building;
        }

        public void Refresh()
        {
            IsSelectable = Vertex.IsSelectable;
            HasOwner = Vertex.Owner != null;
            Color = Vertex.Owner?.Color;
            Building = Vertex.Building;
        }
    }
}
