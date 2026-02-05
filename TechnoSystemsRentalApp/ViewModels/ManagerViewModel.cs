using System;
using System.Windows.Input;
using TechnoSystemsRentalApp.Models;

namespace TechnoSystemsRentalApp.ViewModels
{
    public class ManagerViewModel : BaseViewModel
    {
        private User _currentUser;
        private TariffViewModel _tariffVM;
        private RequestViewModel _requestVM;
        private object _currentView;

        public User CurrentUser
        {
            get => _currentUser;
            set => SetProperty(ref _currentUser, value);
        }

        public TariffViewModel TariffVM
        {
            get => _tariffVM;
            set => SetProperty(ref _tariffVM, value);
        }

        public RequestViewModel RequestVM
        {
            get => _requestVM;
            set => SetProperty(ref _requestVM, value);
        }

        public object CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        public ICommand ShowTariffsCommand { get; }
        public ICommand ShowRequestsCommand { get; }
        public ICommand LogoutCommand { get; }

        public event Action OnLogout;

        public ManagerViewModel(User user)
        {
            CurrentUser = user;
            TariffVM = new TariffViewModel(user);
            RequestVM = new RequestViewModel();

            ShowTariffsCommand = new RelayCommand(_ => ShowTariffs());
            ShowRequestsCommand = new RelayCommand(_ => ShowRequests());
            LogoutCommand = new RelayCommand(_ => OnLogout?.Invoke());

            // По умолчанию показываем тарифы
            ShowTariffs();
        }

        private void ShowTariffs()
        {
            // СОЗДАЕМ View и устанавливаем DataContext
            var tariffView = new Views.TariffListView();
            tariffView.DataContext = TariffVM;  // <- ВАЖНО!
            CurrentView = tariffView;
        }

        private void ShowRequests()
        {
            // СОЗДАЕМ View и устанавливаем DataContext
            var requestView = new Views.RequestView();
            requestView.DataContext = RequestVM;  // <- ВАЖНО!
            CurrentView = requestView;
        }

        public void RefreshAllData()
        {
            TariffVM.RefreshTariffs();
            RequestVM.RefreshRequests();
        }
    }
}