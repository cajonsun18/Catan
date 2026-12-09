using Catan.Core.Enums;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace Catan.Wpf.Converter
{
    public class TerrainTypeToBrushConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Überprüft ob das übergebene Objekt vom Typen TerrainType ist
            // Wenn ja gibt es einen Brush in der ausgewählten Farbe zurück
            // Ansonsten einen Brush.Gray, damit es zu keiner Exception kommt
            if (value is TerrainType terrain)
            {
                switch (terrain)
                {
                    case TerrainType.Forest:
                        return Brushes.ForestGreen;
                    case TerrainType.Hills:
                        return Brushes.Sienna;
                    case TerrainType.Pasture:
                        return Brushes.YellowGreen;
                    case TerrainType.Fields:
                        return Brushes.Goldenrod;
                    case TerrainType.Mountains:
                        return Brushes.SlateGray;
                    case TerrainType.Desert:
                        return Brushes.Tan;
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
