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
    /// Логика взаимодействия для EditAmmunitionWindow.xaml
    /// </summary>
    public partial class EditAmmunitionWindow : Window
    {
        private readonly string connectionString;
        private readonly int ammoId;
        public event EventHandler AmmunitionEdited;

        public EditAmmunitionWindow(string connStr, int id)
        {
            InitializeComponent();
            connectionString = connStr;
            ammoId = id;
            if (ammoId != 0) LoadData();
        }

        private void LoadData()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string q = "SELECT type, quantity FROM ammunition WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@id", ammoId);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        TypeBox.Text = r["type"].ToString();
                        QuantityBox.Text = r["quantity"].ToString();
                    }
                }
            }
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
                MessageBox.Show("Введіть тип боєприпасів.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                if (ammoId == 0)
                {
                    string q = "INSERT INTO ammunition (type, quantity) VALUES (@type, @qty)";
                    MySqlCommand cmd = new MySqlCommand(q, conn);
                    cmd.Parameters.AddWithValue("@type", type);
                    cmd.Parameters.AddWithValue("@qty", qty);
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    string q = "UPDATE ammunition SET type=@type, quantity=@qty WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(q, conn);
                    cmd.Parameters.AddWithValue("@type", type);
                    cmd.Parameters.AddWithValue("@qty", qty);
                    cmd.Parameters.AddWithValue("@id", ammoId);
                    cmd.ExecuteNonQuery();
                }
            }

            AmmunitionEdited?.Invoke(this, EventArgs.Empty);
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}
