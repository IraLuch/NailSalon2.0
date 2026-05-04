using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace NailSalon
{
    /// <summary>
    /// Логика взаимодействия для Timetable.xaml
    /// </summary>
    public partial class Timetable : Window
    {
        private readonly AppContext __appContext;
        private ObservableCollection<Record> _records = new ObservableCollection<Record> ();

        public Timetable()
        {
            InitializeComponent();
            __appContext = new AppContext();

            Loaded += async  (s, e) => await LoadData();
            AllRecodrsListView.ItemsSource = _records;
            Closed += (s, e) =>
            {
                var main = new Wellcome();
                main.Show();
                this.Close();
            };
        }

        private async Task LoadData()
        {
            var rcds = await __appContext.Records.Where(r => r.DateTime >= DateTime.Today).ToListAsync();
            foreach (var record in rcds)
            {
                _records.Add(record);
            }
            FreeRecordsListView.ItemsSource = rcds.Where( r =>!r.IsBusy);

           
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

            this.Close();
        }

        private async void ButtonAdd_Click(object sender, RoutedEventArgs e)
        {
            var window = new EditingRecord();
            window.ShowDialog();
            await LoadData();
        }
    }
}
