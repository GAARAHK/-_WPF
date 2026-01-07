using System;
using System.Globalization;
using System.Windows.Data;

namespace LabTestSystem.Converters
{
    public class TimeToPositionConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length == 3 &&
                values[0] is int startTime &&
                values[1] is int totalTime &&
                values[2] is double containerWidth)
            {
                if (totalTime <= 0) return 0.0;
                return (double)startTime / totalTime * containerWidth;
            }
            return 0.0;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
