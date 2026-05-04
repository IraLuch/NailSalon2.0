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
    /// Логика взаимодействия для EditingMaster.xaml
    /// </summary>
    public partial class EditingMaster : Window
    {
        private readonly AppContext _appContext;

        public EditingMaster()
        {
            InitializeComponent();
            _appContext = new AppContext();
        }

        private void TextBoxFullName_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !IsTextLettersOnly(e.Text);
        }
        private bool IsTextLettersOnly(string text)
        {
            return text.All(c => Char.IsLetter(c));
        }

        private async void Button_reg_Click(object sender, RoutedEventArgs e)
        {
            string fullName = TextBoxFullName.Text.Trim();
            string phone = TextBoxPhone.Text.Trim();

            var master = new Master
            {
                FullName = fullName,
                Phone = phone
            };

            var context = new ValidationContext(master);
            var results = new List<ValidationResult>();



            if (!Validator.TryValidateObject(master, context, results, true))
            {
                MessageBox.Show(string.Join("\n", results.Select(r => r.ErrorMessage)), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                _appContext.Masters.Add(master);
                await _appContext.SaveChangesAsync();
                var masterWindow = new MasterWindow();
                masterWindow.Show();
                this.Close();

            }
            catch
            {
                MessageBox.Show("Ошибка сохранения мастера", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        
        }
    }

}
