using Catan.Core.Enums;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Catan.Wpf.Converter
{
    public class PlayerColorToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Überprüft ob das übergebene Objekt vom Typen PlayerColor ist
            // Wenn ja gibt es einen Brush in der ausgewählten Farbe zurück
            // Ansonsten einen Brush.Gray, damit es zu keiner Exception kommt
            if(value is PlayerColor color)
            {
                switch (color)
                {
                    case PlayerColor.Red:
                        return Brushes.Crimson;
                    case PlayerColor.Blue:
                        return Brushes.DodgerBlue;
                    case PlayerColor.Orange:
                        return Brushes.DarkOrange;
                    case PlayerColor.White:
                        return Brushes.WhiteSmoke;
                    default:
                        return Brushes.Gray;
                }
            }

            return Brushes.Gray;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
