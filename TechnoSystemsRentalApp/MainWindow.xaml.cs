using System.Windows;
using TechnoSystemsRentalApp.ViewModels;

namespace TechnoSystemsRentalApp
{
    public partial class MainWindow : Window
    {
        private MainViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();
            _viewModel = new MainViewModel();
            DataContext = _viewModel;
        }
    }
}