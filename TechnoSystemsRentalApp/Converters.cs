using System;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using TechnoSystemsRentalApp.Models;

namespace TechnoSystemsRentalApp.Converters
{
    // Конвертер для отображения изображений
    public class ImagePathConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            try
            {
                if (value is string imageName && !string.IsNullOrWhiteSpace(imageName))
                {
                    // Ищем в папке bin\Debug\Images
                    string imagePath = @"E:\TechnoSystemsRentalApp\TechnoSystemsRentalApp\TechnoSystemsRentalApp\Images\" + imageName;

                    if (File.Exists(imagePath))
                    {
                        return new Uri(imagePath, UriKind.Absolute);
                    }

                    // Если не нашли, попробуем другие возможные пути
                    string[] otherPaths = {
                        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", imageName),
                        Path.Combine(Directory.GetCurrentDirectory(), "Images", imageName),
                        Path.Combine(AppDomain.CurrentDomain.BaseDirectory, imageName)
                    };

                    foreach (var path in otherPaths)
                    {
                        if (File.Exists(path))
                        {
                            return new Uri(path, UriKind.Absolute);
                        }
                    }
                }

                // Заглушка - если ничего не нашли
                return new Uri(@"E:\TechnoSystemsRentalApp\TechnoSystemsRentalApp\TechnoSystemsRentalApp\bin\Debug\Images\default_tariff.png", UriKind.Absolute);
            }
            catch (Exception)
            {
                // Если совсем всё сломалось - пустая картинка
                return null;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    // Конвертер для цвета статуса заявки
    public class StatusColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int statusId)
            {
                switch (statusId)
                {
                    case RequestStatus.NEW:
                        return new SolidColorBrush(Color.FromRgb(52, 152, 219)); // Синий
                    case RequestStatus.IN_PROCESS:
                        return new SolidColorBrush(Color.FromRgb(243, 156, 18)); // Оранжевый
                    case RequestStatus.CONFIRMED:
                        return new SolidColorBrush(Color.FromRgb(39, 174, 96)); // Зеленый
                    case RequestStatus.REJECTED:
                        return new SolidColorBrush(Color.FromRgb(231, 76, 60)); // Красный
                    case RequestStatus.COMPLETED:
                        return new SolidColorBrush(Color.FromRgb(149, 165, 166)); // Серый
                    default:
                        return new SolidColorBrush(Color.FromRgb(149, 165, 166));
                }
            }
            return new SolidColorBrush(Color.FromRgb(149, 165, 166));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    // Конвертер для цвета количества лицензий
    public class LicenseColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int licenseCount)
            {
                if (licenseCount < 5)
                    return new SolidColorBrush(Color.FromRgb(231, 76, 60)); // Красный
                if (licenseCount < 10)
                    return new SolidColorBrush(Color.FromRgb(243, 156, 18)); // Оранжевый
                return new SolidColorBrush(Color.FromRgb(39, 174, 96)); // Зеленый
            }
            return new SolidColorBrush(Color.FromRgb(0, 0, 0));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    // Конвертер для статуса активности
    public class ActiveStatusConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is bool isActive)
            {
                return isActive ? "Активен" : "Неактивен";
            }
            return "Неизвестно";
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    // Конвертер для преобразования null в Visibility
    public class NullToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value == null ? Visibility.Collapsed : Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

}