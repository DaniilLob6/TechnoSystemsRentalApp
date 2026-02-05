using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using TechnoSystemsRentalApp.Models;

namespace TechnoSystemsRentalApp.ViewModels
{
    public class TariffViewModel : BaseViewModel
    {
        private ObservableCollection<Tariff> _tariffs;
        private User _currentUser;

        public ObservableCollection<Tariff> Tariffs
        {
            get => _tariffs;
            set => SetProperty(ref _tariffs, value);
        }

        public User CurrentUser
        {
            get => _currentUser;
            set => SetProperty(ref _currentUser, value);
        }

        public TariffViewModel(User user = null)
        {
            CurrentUser = user;
            LoadTariffs();

            // Тест: какие данные загрузились
            TestLoadedTariffs();
        }

        private void TestLoadedTariffs()
        {
            Console.WriteLine("=== Тест загруженных тарифов ===");
            if (Tariffs != null)
            {
                foreach (var tariff in Tariffs)
                {
                    Console.WriteLine($"Тариф: {tariff.Name}");
                    Console.WriteLine($"  Image property: '{tariff.Image}'");
                    Console.WriteLine($"  Is null/empty: {string.IsNullOrEmpty(tariff.Image)}");
                    Console.WriteLine($"  Service: {tariff.ServiceName}");
                    Console.WriteLine("---");
                }
            }
            else
            {
                Console.WriteLine("Tariffs is null!");
            }
        }

        private void LoadTariffs()
        {
            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper();
                var tariffList = dbHelper.GetAllTariffs();
                Tariffs = new ObservableCollection<Tariff>(tariffList);

                // Для отладки
                Console.WriteLine($"Загружено тарифов: {tariffList.Count}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке тарифов: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Tariffs = new ObservableCollection<Tariff>();
            }
        }

        public void RefreshTariffs()
        {
            LoadTariffs();
        }
    }
}