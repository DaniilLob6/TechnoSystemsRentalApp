using System;
using System.Windows;
using System.Windows.Controls;
using TechnoSystemsRentalApp.Models;
using TechnoSystemsRentalApp.ViewModels;

namespace TechnoSystemsRentalApp.Views
{
    public partial class RequestView : UserControl
    {
        public RequestView()
        {
            InitializeComponent();
        }

        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is RequestViewModel viewModel)
            {
                viewModel.RefreshRequests();
                MessageBox.Show("Список заявок обновлен", "Обновлено",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void NewRequestButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var dialog = new NewRequestDialog();

                if (DataContext is RequestViewModel viewModel)
                {
                    dialog.DataContext = viewModel;
                }

                dialog.Owner = Application.Current.MainWindow;
                dialog.WindowStartupLocation = WindowStartupLocation.CenterOwner;

                if (dialog.ShowDialog() == true)
                {
                    MessageBox.Show("Новая заявка успешно создана", "Успех",
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании заявки: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ViewButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is Request request)
            {
                ShowRequestDetails(request);
            }
        }

        private void ConfirmButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is Request request)
            {
                var result = MessageBox.Show(
                    $"Подтвердить заявку #{request.Id} от {request.UserFullName}?",
                    "Подтверждение заявки",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes && DataContext is RequestViewModel viewModel)
                {
                    bool success = viewModel.UpdateRequestStatus(request.Id, 3); // 3 = Подтверждена

                    if (success)
                    {
                        MessageBox.Show("Заявка подтверждена", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Не удалось подтвердить заявку", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void RejectButton_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is Request request)
            {
                var result = MessageBox.Show(
                    $"Отклонить заявку #{request.Id} от {request.UserFullName}?",
                    "Отклонение заявки",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes && DataContext is RequestViewModel viewModel)
                {
                    bool success = viewModel.UpdateRequestStatus(request.Id, 4); // 4 = Отклонена

                    if (success)
                    {
                        MessageBox.Show("Заявка отклонена", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Не удалось отклонить заявку", "Ошибка",
                            MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void ShowRequestDetails(Request request)
        {
            string message = $"Детали заявки #{request.Id}\n\n" +
                           $"Клиент: {request.UserFullName}\n" +
                           $"Тариф: {request.TarifName}\n" +
                           $"Дата заявки: {request.Date:dd.MM.yyyy}\n" +
                           $"Количество лицензий: {request.LicenseCount}\n" +
                           $"Стоимость: {request.FullPrice:N0} ₽\n" +
                           $"Статус: {request.RequestStatusName}\n" +
                           $"Дата создания: {request.CreatedDate:dd.MM.yyyy HH:mm}\n";

            if (!string.IsNullOrEmpty(request.Comment))
            {
                message += $"\nКомментарий:\n{request.Comment}";
            }

            MessageBox.Show(message, "Детали заявки",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}