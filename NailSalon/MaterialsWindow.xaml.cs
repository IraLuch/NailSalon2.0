using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;

namespace NailSalon
{
    /// <summary>
    /// Логика взаимодействия для Materials.xaml
    /// </summary>
    public partial class MaterialsWindow : Window
    {
        private ObservableCollection<Material> _materials = new ObservableCollection<Material>();
        private readonly AppContext _appContext;
        public MaterialsWindow()
        {
            InitializeComponent();
          _appContext = new AppContext();
            ListViewMaterials.ItemsSource = _materials;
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
                _materials.Clear();
                var cls = await _appContext.Materials.Where(m => m.IsActive).ToListAsync();
                foreach (var client in cls)
                {
                    _materials.Add(client);
                }
            }
            catch
            {
                MessageBox.Show("Ошибка загрузки материалов", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void Button_reg_Click(object sender, RoutedEventArgs e)
        {
            string mark = TextBoxMark.Text.Trim();
            DateTime validUntil = TextBoxValidUntil.SelectedDate.Value;
            decimal price;
            decimal pricePerUse;
            if (!decimal.TryParse(TextBoxPricePerUse.Text, out pricePerUse) || !decimal.TryParse(TextBoxPrice.Text, out price))
            {
                MessageBox.Show("Введите корректные числовые данные", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (validUntil <= DateTime.Today)
            {
                MessageBox.Show($"Срок годности не может быть позже {DateTime.Today.AddDays(1)}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var material = new Material
            {
                Mark = mark,
                ValidUntil = validUntil,
                Price = price,
                PricePerUse = pricePerUse

            };

            var context = new ValidationContext(material);
            var results = new List<ValidationResult>();



            if (!Validator.TryValidateObject(material, context, results, true))
            {
                MessageBox.Show(string.Join("\n", results.Select(r => r.ErrorMessage)), "Ошибка", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                _appContext.Materials.Add(material);
                await _appContext.SaveChangesAsync();
                _materials.Add(material);

            }
            catch
            {
                MessageBox.Show("Ошибка сохранения материала", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Button_Well_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private async void Button_del_Click(object sender, RoutedEventArgs e)
        {
            var material = ListViewMaterials.SelectedItem as Material;
            if (material == null)
            {
                return;
            }

            try
            {
                material.IsActive = false;
                await _appContext.SaveChangesAsync();
                _materials.Remove(material);
            }
            catch
            {
                MessageBox.Show("Ошибка удаления материала", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void TextBoxMaterialSearch_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            if (string.IsNullOrEmpty(TextBoxMaterialSearch.Text))
            {
                ListViewMaterials.ItemsSource = _materials;
                return;
            }

            var searchMtrs = _materials.Where(m => m.Mark.Contains(TextBoxMaterialSearch.Text));
            ListViewMaterials.ItemsSource = searchMtrs;
           
        }
    }
}
