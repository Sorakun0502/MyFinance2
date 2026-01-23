// Pfad: MyFinance/Pages/NullToVisibilityConverter.cs
// NEUE DATEI erstellen!

using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace MyFinance.Pages
{
    public class NullToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // Wenn kein Bild vorhanden (null) → Zeige Default-Avatar
            // Wenn Bild vorhanden (nicht null) → Verstecke Default-Avatar
            return value == null ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}