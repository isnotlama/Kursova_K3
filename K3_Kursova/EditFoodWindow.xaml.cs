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
    /// Логика взаимодействия для EditFoodWindow.xaml
    /// </summary>
    public partial class EditFoodWindow : Window
    {
        private readonly string connectionString;
        private readonly int foodId;
        public event EventHandler FoodEdited;

        public EditFoodWindow(string connStr, int id)
        {
            InitializeComponent();
            connectionString = connStr;
            foodId = id;
            LoadData();
        }

        private void LoadData()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string q = "SELECT name, quantity FROM food WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@id", foodId);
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
                string q = "UPDATE food SET name=@name, quantity=@qty WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@qty", qty);
                cmd.Parameters.AddWithValue("@id", foodId);
                cmd.ExecuteNonQuery();
            }

            FoodEdited?.Invoke(this, EventArgs.Empty);
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}
