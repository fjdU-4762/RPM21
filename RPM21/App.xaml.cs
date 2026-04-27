using RPM21.Models;
using System;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Data;

namespace RPM21
{
    public partial class App : Application
    {
    }

    public class QuantityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            var warehouseProducts = value as System.Collections.Generic.ICollection<WarehouseProduct>;
            if (warehouseProducts == null)
                return 0;
            return warehouseProducts.Sum(wp => wp.Quantity);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}