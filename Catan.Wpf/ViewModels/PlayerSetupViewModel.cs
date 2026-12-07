using Catan.Core.Enums;
using CommunityToolkit.Mvvm.ComponentModel;
using System.Diagnostics;

namespace Catan.Wpf.ViewModels
{
    public partial class PlayerSetupViewModel : ObservableObject
    {
        [ObservableProperty]
        private string playerName = string.Empty;

        [ObservableProperty]
        private PlayerColor selectedColor;

        public static PlayerColor[] AvailableColors => Enum.GetValues<PlayerColor>();

        public override string ToString() => $"{PlayerName} ({SelectedColor})";

        partial void OnPlayerNameChanged(string value)
        {
            Debug.WriteLine(ToString());
        }

        partial void OnSelectedColorChanged(PlayerColor value)
        {
            Debug.WriteLine(ToString());
        }
    }
}
