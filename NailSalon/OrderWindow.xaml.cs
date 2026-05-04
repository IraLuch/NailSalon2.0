using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Media3D;

namespace NailSalon
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class OrderWindow : Window
    {
        private readonly AppContext _appContext;
        private readonly Service _service;
        private string _address;

        public OrderWindow(Service service)
        {
            InitializeComponent();
            _service = service;
            _appContext = new AppContext();
            Loaded += async (e, s) => await LoadData();
        }

        private async Task LoadData()
        {
            try
            {
                ComboBoxClient.ItemsSource = await _appContext.Clients.Include(o => o.Orders).ThenInclude(r => r.Record)
                    .Include(o => o.Orders).ThenInclude(s => s.Service).ToListAsync();
                ComboBoxMaster.ItemsSource = await _appContext.Masters.Include(o => o.Orders).ThenInclude(r => r.Record)
                    .Include(o => o.Orders).ThenInclude(s => s.Service).ToListAsync();
                ComboBoxRecord.ItemsSource = await _appContext.Records.Where(r => !r.IsBusy && r.DateTime >= DateTime.Today).ToArrayAsync();
            }
            catch
            {
                MessageBox.Show("Ошибка загрузки данных", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void Button_reg_Click(object sender, RoutedEventArgs e)
        {
            var client = ComboBoxClient.SelectedItem as Client;
            var master = ComboBoxMaster.SelectedItem as Master;
            var record = ComboBoxRecord.SelectedItem as Record;

            if (client == null || record == null || master == null)
            {
                MessageBox.Show("Запоните все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var clientIsBusy = client.Orders.Any(o => o.Record.DateTime == record.DateTime);
            var masterIsBusy = master.Orders.Any(o => o.Record.DateTime == record.DateTime);

            if (masterIsBusy)
            {
                MessageBox.Show("На это время мастер уже занят!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (clientIsBusy)
            {
                MessageBox.Show("На это время клиент уже записан!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var order = new Order
            {
                ServiceId = _service.Id,
                MasterId = master.Id,
                ClientId = client.Id,
                RecordId = record.Id,
                Addres = _address

            };

            try
            {
                _appContext.Orders.Add(order);
                record.IsBusy = true;
                await _appContext.SaveChangesAsync();
                await LoadData();

            }
            catch
            {
                MessageBox.Show("Ошибка сохранения записи", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }


        }

        private void Button_home_Click(object sender, RoutedEventArgs e)
        {
            if (CheckBoxHome.IsChecked == true)
            {
                _address = TextBoxAddress.Text;
                MessageBox.Show("Оформлен выезд на дом. \nНе забудьте нажать кнопку записать", "Информация", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            else
            {
                MessageBox.Show("Вы забыли поставить флажок или ввести адрес", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CheckBoxHome_Unchecked(object sender, RoutedEventArgs e)
        {
       
            TextBoxAddress.Text = string.Empty;
        }




    }
}
