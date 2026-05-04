using System.Windows;

namespace NailSalon
{
    /// <summary>
    /// Логика взаимодействия для Wellcome.xaml
    /// </summary>
    public partial class Wellcome : Window
    {
        public Wellcome()
        {
            InitializeComponent();
        }

        private void Button_client_Click(object sender, RoutedEventArgs e)
        {
            ClientWindow client = new ClientWindow();
            client.Show();
            this.Hide();
        }

        private void Button_master_Click(object sender, RoutedEventArgs e)
        {
            MasterWindow master = new MasterWindow();
            master.Show();
            this.Hide();
        }

        private void Button_main_Click(object sender, RoutedEventArgs e)
        {
            Main main = new Main();
            main.Show();
            this.Hide();
        }

        private void Button_materials_Click(object sender, RoutedEventArgs e)
        {
            MaterialsWindow materials = new MaterialsWindow();
            materials.Show();
            this.Hide();
        }

        private void Button_time_Click(object sender, RoutedEventArgs e)
        {
            Timetable time = new Timetable();
            time.Show();
            this.Hide();
        }
    }
}
