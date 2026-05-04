using MaterialDesignThemes.Wpf;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace NailSalon
{
    /// <summary>
    /// Логика взаимодействия для Client.xaml
    /// </summary>
    public partial class ClientWindow : Window
    {
        private ObservableCollection<Client> _clients = new ObservableCollection<Client>();
        private readonly AppContext _appContext;
        public ClientWindow()
        {
            InitializeComponent();
             _appContext = new AppContext();
            ComboBoxClient.ItemsSource = _clients;
            Loaded += async (e, s) => await LoadData();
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
                _clients.Clear();
                var cls = await _appContext.Clients.Include(o => o.Orders).ThenInclude(s => s.Service)
                    .Include(o => o.Orders).ThenInclude(r => r.Record).ToListAsync();
            foreach (var client in cls)
            {
                _clients.Add(client);
            }

            

            }
            catch 
            {
                MessageBox.Show("Ошибка загрузки клиентов", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Button_edit_Click(object sender, RoutedEventArgs e)
        {
            EditingClient editingClient = new EditingClient();
            editingClient.ShowDialog();
           
        }

        private void Button_wel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void ComboBoxClient_SelectedChanged(object sender, SelectionChangedEventArgs e)
        {
            var client = ComboBoxClient.SelectedItem as Client;
            if (client != null)
            {
                ListOfClients.ItemsSource = client.Orders;
            }
        }
    }
}
