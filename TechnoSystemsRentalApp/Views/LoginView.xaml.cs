using System.Windows;
using System.Windows.Controls;
using TechnoSystemsRentalApp.ViewModels;

namespace TechnoSystemsRentalApp.Views
{
    public partial class LoginView : UserControl
    {
        public LoginView()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            if (DataContext is LoginViewModel viewModel)
            {
                // Привязка PasswordBox к ViewModel
                txtPassword.PasswordChanged += (s, args) =>
                {
                    viewModel.Password = txtPassword.Password;
                };
            }
        }
    }
}