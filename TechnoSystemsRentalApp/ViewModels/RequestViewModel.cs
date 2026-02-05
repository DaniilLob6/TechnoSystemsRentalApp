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
        private int _selectedStatusFilter = 0; // Все

        public ObservableCollection<Request> Requests
        {
            get => _requests;
            set
            {
                SetProperty(ref _requests, value);
                FilterRequests();
            }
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

        // Коллекция для фильтра статусов
        public List<StatusFilterItem> StatusFilters { get; } = new List<StatusFilterItem>
        {
            new StatusFilterItem { Id = 0, Name = "Все" },
            new StatusFilterItem { Id = 1, Name = "Новые" },
            new StatusFilterItem { Id = 2, Name = "В обработке" },
            new StatusFilterItem { Id = 3, Name = "Подтвержденные" },
            new StatusFilterItem { Id = 4, Name = "Отклоненные" },
            new StatusFilterItem { Id = 5, Name = "Завершенные" }
        };

        public List<User> Clients { get; private set; }
        public List<Tariff> Tariffs { get; private set; }

        public RequestViewModel()
        {
            Requests = new ObservableCollection<Request>();
            FilteredRequests = new ObservableCollection<Request>();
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

                Console.WriteLine($"Загружено заявок: {requestList.Count}");
                Console.WriteLine($"Загружено клиентов: {Clients.Count}");
                Console.WriteLine($"Загружено тарифов: {Tariffs.Count}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);

                Requests = new ObservableCollection<Request>();
                Clients = new List<User>();
                Tariffs = new List<Tariff>();
            }
        }

        private void FilterRequests()
        {
            if (Requests == null || !Requests.Any())
            {
                FilteredRequests = new ObservableCollection<Request>();
                return;
            }

            IEnumerable<Request> filtered = Requests;

            // Поиск
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                string searchLower = SearchText.ToLower();
                filtered = filtered.Where(r =>
                    (r.UserFullName?.ToLower() ?? "").Contains(searchLower) ||
                    r.Id.ToString().Contains(SearchText));
            }

            // Фильтрация по статусу (0 = Все)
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
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при обновлении статуса: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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
                    return true;
                }

                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при создании заявки: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }
        }
    }

    // Вспомогательный класс для фильтра статусов
    public class StatusFilterItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}