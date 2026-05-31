using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace K3_Kursova
{
    /// <summary>
    /// Логика взаимодействия для AddVehicleWindow.xaml
    /// </summary>
    public partial class AddVehicleWindow : Window
    {
        private string connectionString;
        public event EventHandler VehicleAdded;

        public AddVehicleWindow(string connStr)
        {
            InitializeComponent();
            connectionString = connStr;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string type = TypeBox.Text.Trim();
            if (!int.TryParse(QuantityBox.Text.Trim(), out int qty))
            {
                MessageBox.Show("Введіть коректну кількість.");
                return;
            }

            if (string.IsNullOrEmpty(type))
            {
                MessageBox.Show("Введіть тип техніки.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string q = "INSERT INTO vehicles (type, quantity) VALUES (@type, @qty)";
                MySqlCommand cmd = new MySqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@type", type);
                cmd.Parameters.AddWithValue("@qty", qty);
                cmd.ExecuteNonQuery();
            }

            VehicleAdded?.Invoke(this, EventArgs.Empty);
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => this.Close();
    }
}
