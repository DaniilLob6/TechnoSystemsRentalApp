using System.Collections.Generic;
using System.Collections.ObjectModel;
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
        }

        private void LoadTariffs()
        {
            DatabaseHelper dbHelper = new DatabaseHelper();
            List<Tariff> tariffList = dbHelper.GetAllTariffs();
            Tariffs = new ObservableCollection<Tariff>(tariffList);
        }

        public void RefreshTariffs()
        {
            LoadTariffs();
        }
    }
}