using Catan.Core.Enums;
using Catan.Core.Models;
using CommunityToolkit.Mvvm.ComponentModel;

namespace Catan.Wpf.ViewModels
{
    public partial class ResourceSupplyViewModel : ObservableObject
    {
        private ResourceSupply resourceSupply;

        [ObservableProperty]
        private int wood;
        [ObservableProperty]
        private int brick;
        [ObservableProperty]
        private int wool;
        [ObservableProperty]
        private int grain;
        [ObservableProperty]
        private int ore;

        public ResourceSupplyViewModel(ResourceSupply resourceSupply)
        {
            this.resourceSupply = resourceSupply;
            Refresh();
        }

        // Diese Methode wird benötigt, damit die Daten aus dem Spielerobjekt 
        // an die einzelnen Resourcen usw. weitergegeben werden. Nur dann
        // bekommt die UI mit, dass sich die Daten verändert haben.
        // Das hängt damit zusammen, dass ein Dictionary oder Liste nicht die 
        // Interfaces INotifyPropertyChanged oder INotifyCollectionChanged
        // implementieren. Diese sind aber dafür zuständig, dass die UI aktualisiert
        // wird
        public void Refresh()
        {
            Wood = resourceSupply.GetCount(ResourceType.Wood);
            Brick = resourceSupply.GetCount(ResourceType.Brick);
            Wool = resourceSupply.GetCount(ResourceType.Wool);
            Grain = resourceSupply.GetCount(ResourceType.Grain);
            Ore = resourceSupply.GetCount(ResourceType.Ore);
        }
    }
}
