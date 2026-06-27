using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace SportMaster.Services;

public sealed class DiscountBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var sale = value is int intSale ? intSale : 0;
        var mode = parameter as string ?? "label";

        if (mode == "sale")
        {
            if (sale > 15)
            {
                return new SolidColorBrush(Color.FromRgb(42, 157, 143));
            }

            return Brushes.White;
        }

        if (mode == "text")
        {
            return sale > 15
                ? Brushes.White
                : new SolidColorBrush(Color.FromRgb(31, 41, 55));
        }

        return new SolidColorBrush(Color.FromRgb(31, 41, 55));
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
    {
        throw new NotSupportedException();
    }
}
