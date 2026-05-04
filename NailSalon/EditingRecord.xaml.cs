using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace NailSalon
{
    /// <summary>
    /// Логика взаимодействия для EditingClient.xaml
    /// </summary>
    public partial class EditingRecord: Window
    {
        private readonly AppContext _appContext;

        public EditingRecord()
        {
            InitializeComponent();
            _appContext = new AppContext();
        }

        private async void Button_Reg_Click(object sender, RoutedEventArgs e)
        {
            DateTime date = DatepickerDate.SelectedDate.Value;
            TimeSpan time;

            if (date <= DateTime.Today)
            {
                MessageBox.Show($"Дата не может быть позже {DateTime.Today.AddDays(1)}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            if (!TimeSpan.TryParseExact(TextBoxTime.Text, "hh\\:mm",null, out time))
            {
                MessageBox.Show("Введите время в формате ЧЧ:ММ");
                return;
            }

            TimeSpan start = new TimeSpan(9, 0, 0);   
            TimeSpan end = new TimeSpan(19, 0, 0);  

            if (time < start || time > end)
            {
                MessageBox.Show("Время должно быть с 09:00 до 19:00");
                return;
            }
            var record = new Record
            {
                DateTime = date + time
            };

            var context = new ValidationContext(record);
            var results = new List<ValidationResult>();



            if (!Validator.TryValidateObject(record, context, results, true))
            {
                MessageBox.Show(string.Join("\n", results.Select(r => r.ErrorMessage)), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {

            _appContext.Records.Add(record);
            await _appContext.SaveChangesAsync();
                this.Close();

            }
            catch
            {
                MessageBox.Show("Ошибка сохранения окошка", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

    }
}
