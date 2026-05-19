using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace YurtOtomasyonu.WPF.Converters
{
    // bool AktifMi -> badge style key
    // (DataGrid template içinde doğrudan kullanılmak üzere)
    public class BoolToBadgeConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value is bool b && b ? "BadgeSuccess" : "BadgeDanger";

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
