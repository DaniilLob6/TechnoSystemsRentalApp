using System;
using System.Windows;
using System.Windows.Input;
using TechnoSystemsRentalApp.Models;

namespace TechnoSystemsRentalApp.ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private string _login;
        private string _password;
        private string _errorMessage;

        public string Login
        {
            get => _login;
            set => SetProperty(ref _login, value);
        }

        public string Password
        {
            get => _password;
            set => SetProperty(ref _password, value);
        }

        public string ErrorMessage
        {
            get => _errorMessage;
            set => SetProperty(ref _errorMessage, value);
        }

        public ICommand LoginCommand { get; }
        public ICommand GuestCommand { get; }

        public event Action<User> OnLoginSuccess;
        public event Action OnGuestLogin;

        public LoginViewModel()
        {
            LoginCommand = new RelayCommand(ExecuteLogin);
            GuestCommand = new RelayCommand(ExecuteGuestLogin);
        }

        private void ExecuteLogin(object parameter)
        {
            if (string.IsNullOrWhiteSpace(Login) || string.IsNullOrWhiteSpace(Password))
            {
                ErrorMessage = "Пожалуйста, введите логин и пароль";
                return;
            }

            try
            {
                DatabaseHelper dbHelper = new DatabaseHelper();
                User user = dbHelper.AuthenticateUser(Login, Password);

                if (user != null)
                {
                    if (user.RoleId == Role.MANAGER || user.RoleId == Role.ADMIN)
                    {
                        ErrorMessage = "";
                        OnLoginSuccess?.Invoke(user);
                    }
                    else
                    {
                        ErrorMessage = "Только менеджеры и администраторы могут входить через это приложение";
                    }
                }
                else
                {
                    ErrorMessage = "Неверный логин или пароль";
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"Ошибка при входе: {ex.Message}";
            }
        }

        private void ExecuteGuestLogin(object parameter)
        {
            ErrorMessage = "";
            OnGuestLogin?.Invoke();
        }
    }
}