using System.Windows;
using System.Windows.Controls;

namespace TechnoSystemsRentalApp.Views
{
    public partial class GuestView : UserControl
    {
        public GuestView()
        {
            InitializeComponent();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            // Возврат на экран входа
            var mainWindow = Application.Current.MainWindow as MainWindow;
            if (mainWindow?.DataContext is MainViewModel mainVM)
            {
                // Вызываем метод возврата к логину
                var method = mainVM.GetType().GetMethod("ShowLoginView");
                method?.Invoke(mainVM, null);
            }
        }
    }
}