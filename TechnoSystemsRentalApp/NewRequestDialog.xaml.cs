using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using TechnoSystemsRentalApp.Models;
using TechnoSystemsRentalApp.ViewModels;

namespace TechnoSystemsRentalApp
{
    public partial class NewRequestDialog : Window
    {
        private RequestViewModel _viewModel;

        public NewRequestDialog()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is RequestViewModel vm)
            {
                _viewModel = vm;

                // Заполняем комбобоксы
                ClientComboBox.ItemsSource = _viewModel.Clients;
                TariffComboBox.ItemsSource = _viewModel.Tariffs;

                if (_viewModel.Clients?.Count > 0)
                    ClientComboBox.SelectedIndex = 0;
                if (_viewModel.Tariffs?.Count > 0)
                    TariffComboBox.SelectedIndex = 0;

                UpdatePrice();
            }
        }

        private void TariffComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdatePrice();
        }

        private void LicenseCountTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdatePrice();
        }

        private void UpdatePrice()
        {
            try
            {
                if (TariffComboBox.SelectedItem is Tariff selectedTariff)
                {
                    if (int.TryParse(LicenseCountTextBox.Text, out int licenseCount) && licenseCount > 0)
                    {
                        decimal totalPrice = selectedTariff.Price * licenseCount;
                        PriceTextBox.Text = totalPrice.ToString("N0") + " ₽";

                        // Проверка доступности лицензий
                        if (licenseCount > selectedTariff.FreeLicense)
                        {
                            ErrorMessage.Text = $"Недостаточно лицензий. Доступно: {selectedTariff.FreeLicense}";
                            ErrorMessage.Visibility = Visibility.Visible;
                        }
                        else
                        {
                            ErrorMessage.Text = "";
                            ErrorMessage.Visibility = Visibility.Collapsed;
                        }
                    }
                    else
                    {
                        PriceTextBox.Text = "0 ₽";
                    }
                }
            }
            catch (Exception)
            {
                PriceTextBox.Text = "Ошибка расчета";
            }
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !char.IsDigit(e.Text, 0);
        }

        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (ClientComboBox.SelectedItem == null ||
                    TariffComboBox.SelectedItem == null)
                {
                    ErrorMessage.Text = "Заполните все обязательные поля";
                    ErrorMessage.Visibility = Visibility.Visible;
                    return;
                }

                if (!int.TryParse(LicenseCountTextBox.Text, out int licenseCount) ||
                    licenseCount <= 0)
                {
                    ErrorMessage.Text = "Введите корректное количество лицензий";
                    ErrorMessage.Visibility = Visibility.Visible;
                    return;
                }

                var selectedTariff = TariffComboBox.SelectedItem as Tariff;
                if (licenseCount > selectedTariff.FreeLicense)
                {
                    ErrorMessage.Text = "Недостаточно свободных лицензий в выбранном тарифе";
                    ErrorMessage.Visibility = Visibility.Visible;
                    return;
                }

                // Используем правильные константы
                const int REQUEST_STATUS_NEW = 1;

                var newRequest = new Request
                {
                    UserId = (int)ClientComboBox.SelectedValue,
                    TarifId = (int)TariffComboBox.SelectedValue,
                    LicenseCount = licenseCount,
                    Date = StartDatePicker.SelectedDate ?? DateTime.Now,
                    FullPrice = selectedTariff.Price * licenseCount,
                    RequestStatusId = REQUEST_STATUS_NEW,
                    Comment = CommentTextBox.Text
                };

                if (DataContext is RequestViewModel viewModel)
                {
                    bool success = viewModel.CreateNewRequest(newRequest);
                    if (success)
                    {
                        DialogResult = true;
                        Close();
                    }
                    else
                    {
                        ErrorMessage.Text = "Ошибка при создании заявки";
                        ErrorMessage.Visibility = Visibility.Visible;
                    }
                }
            }
            catch (Exception ex)
            {
                ErrorMessage.Text = $"Ошибка: {ex.Message}";
                ErrorMessage.Visibility = Visibility.Visible;
            }
        }
    }
}