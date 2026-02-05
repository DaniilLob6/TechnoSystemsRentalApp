using System.Windows;
using TechnoSystemsRentalApp.Models;
using TechnoSystemsRentalApp.ViewModels;

namespace TechnoSystemsRentalApp
{
    public class MainViewModel : BaseViewModel
    {
        private object _currentView;

        public object CurrentView
        {
            get => _currentView;
            set => SetProperty(ref _currentView, value);
        }

        public MainViewModel()
        {
            // Начинаем с окна входа
            ShowLoginView();
        }

        private void ShowLoginView()
        {
            var loginVM = new LoginViewModel();
            loginVM.OnLoginSuccess += OnLoginSuccess;
            loginVM.OnGuestLogin += OnGuestLogin;

            var loginView = new Views.LoginView();
            loginView.DataContext = loginVM;

            CurrentView = loginView;
        }

        private void OnLoginSuccess(User user)
        {
            if (user.RoleId == Role.MANAGER || user.RoleId == Role.ADMIN)
            {
                ShowManagerView(user);
            }
            else
            {
                MessageBox.Show("Доступ запрещен. Только для менеджеров и администраторов.",
                    "Ошибка доступа", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void OnGuestLogin()
        {
            ShowGuestView();
        }

        private void ShowManagerView(User user)
        {
            var managerVM = new ManagerViewModel(user);
            managerVM.OnLogout += ShowLoginView;

            var managerView = new Views.ManagerView();
            managerView.DataContext = managerVM;

            CurrentView = managerView;
        }

        private void ShowGuestView()
        {
            var guestVM = new TariffViewModel();
            var guestView = new Views.GuestView();
            guestView.DataContext = guestVM;

            CurrentView = guestView;
        }
    }
}