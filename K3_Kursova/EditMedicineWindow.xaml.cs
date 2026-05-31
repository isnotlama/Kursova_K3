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
    /// Логика взаимодействия для EditMedicineWindow.xaml
    /// </summary>
    public partial class EditMedicineWindow : Window
    {
        private readonly string connectionString;
        private readonly int medicineId;
        public event EventHandler MedicineEdited;

        public EditMedicineWindow(string connStr, int id)
        {
            InitializeComponent();
            connectionString = connStr;
            medicineId = id;
            LoadData();
        }

        private void LoadData()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string q = "SELECT name, quantity FROM medicine WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@id", medicineId);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        NameBox.Text = r["name"].ToString();
                        QuantityBox.Text = r["quantity"].ToString();
                    }
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string name = NameBox.Text.Trim();
            if (!int.TryParse(QuantityBox.Text.Trim(), out int qty))
            {
                MessageBox.Show("Введіть коректну кількість.");
                return;
            }

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введіть назву.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string q = "UPDATE medicine SET name=@name, quantity=@qty WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@qty", qty);
                cmd.Parameters.AddWithValue("@id", medicineId);
                cmd.ExecuteNonQuery();
            }

            MedicineEdited?.Invoke(this, EventArgs.Empty);
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}