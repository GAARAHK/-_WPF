using System;
using System.Globalization;
using System.Windows.Data;

namespace LabTestSystem.Converters
{
    public class PercentageToCircularPathConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is double percentage || (value is int iVal && double.TryParse(iVal.ToString(), out percentage)))
            {
                // Ensure percentage is between 0 and 99.99 (100 causes full circle calculation issues with Arc segment sometimes)
                if (percentage >= 100) percentage = 99.99;
                if (percentage < 0) percentage = 0;

                double radius = 50;
                double centerX = 50;
                double centerY = 50;

                // Start at top (12 o'clock) -> -90 degrees
                // Angle in radians
                double angle = (percentage * 360) / 100;
                double angleRad = (angle - 90) * Math.PI / 180.0;

                double endX = centerX + radius * Math.Cos(angleRad);
                double endY = centerY + radius * Math.Sin(angleRad);

                int isLargeArc = angle > 180 ? 1 : 0;

                // M startX,startY A radiusX,radiusY rotation isLargeArc sweepDirection endX,endY
                // Start is always 50,0 (top middle)
                return $"M 50,0 A 50,50 0 {isLargeArc} 1 {endX.ToString(CultureInfo.InvariantCulture)},{endY.ToString(CultureInfo.InvariantCulture)}";
            }
            return "M 50,0 A 50,50 0 0 1 50,0"; // Empty or full circle fallback
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
