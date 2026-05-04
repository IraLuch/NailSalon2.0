using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace NailSalon
{
    /// <summary>
    /// Логика взаимодействия для Master.xaml
    /// </summary>
    public partial class MasterWindow : Window
    {
        private readonly AppContext _appContext;
        private ObservableCollection<Master> _masters = new ObservableCollection<Master>(); 
        
        public MasterWindow()
        {
            InitializeComponent();
           _appContext = new AppContext();
            ComboBoxMaster.ItemsSource = _masters;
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
                _masters.Clear();
                var cls = await _appContext.Masters.Include(o => o.Orders).ThenInclude(r => r.Record)
                    .Include(o => o.Orders).ThenInclude(s => s.Service).ToListAsync();
                foreach (var client in cls)
                {
                    _masters.Add(client);
                }
            }
            catch
            {
                MessageBox.Show("Ошибка загрузки мастеров", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ComboBoxMaster_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var master = ComboBoxMaster.SelectedItem as Master;
            if (master != null)
            {
                ListOfMaster.ItemsSource = master.Orders;
            }
        }

        private void Button_edit_Click(object sender, RoutedEventArgs e)
        {
            EditingMaster editingMaster = new EditingMaster();
            editingMaster.ShowDialog();

        }

        private void Button_wel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
