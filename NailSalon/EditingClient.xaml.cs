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
    public partial class EditingClient : Window
    {
        private readonly AppContext _appContext;

        public EditingClient()
        {
            InitializeComponent();
            _appContext = new AppContext();
        }

        private async void Button_Reg_Click(object sender, RoutedEventArgs e)
        {
            string fullName = TextBoxFullName.Text.Trim();
            string phone = TextBoxPhone.Text.Trim();

            var client = new Client
            {
                FullName = fullName,
                Phone = phone
            };

            var context = new ValidationContext(client);
            var results = new List<ValidationResult>();



            if (!Validator.TryValidateObject(client, context, results, true))
            {
                MessageBox.Show(string.Join("\n", results.Select(r => r.ErrorMessage)), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
            _appContext.Clients.Add(client);
            await _appContext.SaveChangesAsync();
                var clientWindow = new ClientWindow();
                clientWindow.Show();
                this.Close();

            }
            catch
            {
                MessageBox.Show("Ошибка сохранения клиента", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

    }
}
