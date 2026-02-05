using System.Windows;
using System.Windows.Controls;
using TechnoSystemsRentalApp.Models;
using TechnoSystemsRentalApp.ViewModels;

namespace TechnoSystemsRentalApp.Views
{
    public partial class TariffListView : UserControl
    {
        public TariffListView()
        {
            InitializeComponent();
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is TariffViewModel viewModel)
            {
                viewModel.RefreshTariffs();
                MessageBox.Show("Список тарифов обновлен", "Обновлено",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void AddTariffButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция добавления тарифа в разработке", "Информация",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is Tariff tariff)
            {
                MessageBox.Show($"Редактирование тарифа: {tariff.Name}\nID: {tariff.Id}",
                    "Редактирование", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is Tariff tariff)
            {
                var result = MessageBox.Show(
                    $"Удалить тариф \"{tariff.Name}\"?\n\nЭто действие нельзя отменить.",
                    "Подтверждение удаления",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    MessageBox.Show($"Тариф \"{tariff.Name}\" удален", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }
    }
}