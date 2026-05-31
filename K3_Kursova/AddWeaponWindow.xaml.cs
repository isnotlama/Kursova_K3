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
    /// Логика взаимодействия для AddWeaponWindow.xaml
    /// </summary>
    public partial class AddWeaponWindow : Window
    {
        private string connectionString;
        public event EventHandler WeaponAdded;

        public AddWeaponWindow(string connStr)
        {
            InitializeComponent();
            connectionString = connStr;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string name = NameBox.Text.Trim();
            string type = TypeBox.Text.Trim();
            string caliber = CaliberBox.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Введіть назву.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string q = "INSERT INTO weapons (name, type, caliber) VALUES (@name, @type, @caliber)";
                MySqlCommand cmd = new MySqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@type", type);
                cmd.Parameters.AddWithValue("@caliber", caliber);
                cmd.ExecuteNonQuery();
            }

            WeaponAdded?.Invoke(this, EventArgs.Empty);
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => this.Close();
    }
}
