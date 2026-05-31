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
    /// Логика взаимодействия для EditVehicleWindow.xaml
    /// </summary>
    public partial class EditVehicleWindow : Window
    {
        private readonly string connectionString;
        private readonly int vehicleId;
        public event EventHandler VehicleEdited;

        public EditVehicleWindow(string connStr, int id)
        {
            InitializeComponent();
            connectionString = connStr;
            vehicleId = id;
            if (vehicleId != 0) LoadData();
        }

        private void LoadData()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string q = "SELECT type, name, quantity FROM vehicles WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@id", vehicleId);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        TypeBox.Text = r["type"].ToString();
                        NameBox.Text = r["name"].ToString();
                        QuantityBox.Text = r["quantity"].ToString();
                    }
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string type = TypeBox.Text.Trim();
            string name = NameBox.Text.Trim();
            if (!int.TryParse(QuantityBox.Text.Trim(), out int qty))
            {
                MessageBox.Show("Введіть коректну кількість.");
                return;
            }

            if (string.IsNullOrEmpty(type) || string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Заповніть всі поля.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                if (vehicleId == 0)
                {
                    string q = "INSERT INTO vehicles (type, name, quantity) VALUES (@type, @name, @qty)";
                    MySqlCommand cmd = new MySqlCommand(q, conn);
                    cmd.Parameters.AddWithValue("@type", type);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@qty", qty);
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    string q = "UPDATE vehicles SET type=@type, name=@name, quantity=@qty WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(q, conn);
                    cmd.Parameters.AddWithValue("@type", type);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@qty", qty);
                    cmd.Parameters.AddWithValue("@id", vehicleId);
                    cmd.ExecuteNonQuery();
                }
            }

            VehicleEdited?.Invoke(this, EventArgs.Empty);
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}
