using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using TechnoSystemsRentalApp.Models;

namespace TechnoSystemsRentalApp.ViewModels
{
    public class RequestViewModel : BaseViewModel
    {
        private ObservableCollection<Request> _requests;
        private ObservableCollection<Request> _filteredRequests;
        private string _searchText;
        private int _selectedStatusFilter;
        private Request _selectedRequest;

        private List<User> _clients;
        private List<Tariff> _tariffs;

        public ObservableCollection<Request> Requests
        {
            get => _requests;
            set => SetProperty(ref _requests, value);
        }

        public ObservableCollection<Request> FilteredRequests
        {
            get => _filteredRequests;
            set => SetProperty(ref _filteredRequests, value);
        }

        public string SearchText
        {
            get => _searchText;
            set
            {
                SetProperty(ref _searchText, value);
                FilterRequests();
            }
        }

        public int SelectedStatusFilter
        {
            get => _selectedStatusFilter;
            set
            {
                SetProperty(ref _selectedStatusFilter, value);
                FilterRequests();
            }
        }

        public Request SelectedRequest
        {
            get => _selectedRequest;
            set => SetProperty(ref _selectedRequest, value);
        }

        public List<User> Clients
        {
            get => _clients;
            set => SetProperty(ref _clients, value);
        }

        public List<Tariff> Tariffs
        {
            get => _tariffs;
            set => SetProperty(ref _tariffs, value);
        }

        public RequestViewModel()
        {
            Requests = new ObservableCollection<Request>();
            FilteredRequests = new ObservableCollection<Request>();
            SelectedStatusFilter = 0; // Все

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper();

                // Загрузка заявок
                var requestList = dbHelper.GetAllRequests();
                Requests = new ObservableCollection<Request>(requestList);

                // Загрузка клиентов
                Clients = dbHelper.GetAllClients();

                // Загрузка тарифов
                Tariffs = dbHelper.GetAllTariffs();

                FilterRequests();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void FilterRequests()
        {
            if (Requests == null) return;

            var filtered = Requests.AsEnumerable();

            // Поиск
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                string searchLower = SearchText.ToLower();
                filtered = filtered.Where(r =>
                    r.UserFullName.ToLower().Contains(searchLower) ||
                    r.Id.ToString().Contains(SearchText));
            }

            // Фильтрация по статусу
            if (SelectedStatusFilter > 0)
            {
                filtered = filtered.Where(r => r.RequestStatusId == SelectedStatusFilter);
            }

            // Сортировка по дате (новые сверху)
            filtered = filtered.OrderByDescending(r => r.Date);

            FilteredRequests = new ObservableCollection<Request>(filtered);
        }

        public void RefreshRequests()
        {
            LoadData();
        }

        public bool UpdateRequestStatus(int requestId, int newStatus)
        {
            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper();
                bool success = dbHelper.UpdateRequestStatus(requestId, newStatus);

                if (success)
                {
                    RefreshRequests();
                }

                return success;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении статуса: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }

        public bool CreateNewRequest(Request newRequest)
        {
            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper();
                bool success = dbHelper.CreateRequest(newRequest);

                if (success)
                {
                    RefreshRequests();
                }

                return success;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании заявки: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }
    }
}