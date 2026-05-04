using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace NailSalon
{
    /// <summary>
    /// Логика взаимодействия для Main.xaml
    /// </summary>
    public partial class Main : Window
    {
        private readonly AppContext _appContext;

        private ObservableCollection<Service> _service = new ObservableCollection<Service>();
        public Main()
        {
            InitializeComponent();
            _appContext = new AppContext();
            ServicesList.ItemsSource = _service;
            Loaded += async (s, e) => await LoadData();
            Closed += (s, e) =>
            {
                var main = new Wellcome();
                main.Show();
                this.Close();
            };
        }

        private async Task LoadData()
        {
            try
            {
                _service.Clear();
                var srv = await _appContext.Services.ToListAsync();
                foreach (var service in srv)
                {
                    _service.Add(service);
                }
            }
            catch
            {
                MessageBox.Show("Ошибка загрузки услуг", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Order_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            Service service = btn.Tag as Service;
            OrderWindow order = new OrderWindow(service);
            order.ShowDialog();


        }

      
    }
}
