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
    /// Логика взаимодействия для EditWeaponWindow.xaml
    /// </summary>
    public partial class EditWeaponWindow : Window
    {
        private readonly string connectionString;
        private readonly int weaponId;
        public event EventHandler WeaponEdited;

        // ammo controls: (ammoId, TextBox for quantity)
        private List<(int ammoId, TextBox qtyBox)> ammoControls = new List<(int, TextBox)>();

        public EditWeaponWindow(string connStr, int id)
        {
            InitializeComponent();
            connectionString = connStr;
            weaponId = id;
            LoadAmmoList();
            if (weaponId != 0) LoadData();
        }

        private void LoadAmmoList()
        {
            AmmoPanel.Children.Clear();
            ammoControls.Clear();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string q = "SELECT id, type FROM ammunition ORDER BY type";
                MySqlCommand cmd = new MySqlCommand(q, conn);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        int id = Convert.ToInt32(r["id"]);
                        string type = r["type"].ToString();
                        var sp = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(3) };
                        var lbl = new Label { Content = type, Width = 300, VerticalAlignment = VerticalAlignment.Center };
                        var tb = new TextBox { Width = 80, Text = "0" };
                        sp.Children.Add(lbl);
                        sp.Children.Add(tb);
                        AmmoPanel.Children.Add(sp);
                        ammoControls.Add((id, tb));
                    }
                }
            }
        }

        private void LoadData()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string q = "SELECT name, type, caliber FROM weapons WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@id", weaponId);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        NameBox.Text = r["name"].ToString();
                        TypeBox.Text = r["type"].ToString();
                        CaliberBox.Text = r["caliber"].ToString();
                    }
                }

                // Завантажити кількості боєприпасів для цієї зброї
                string q2 = "SELECT ammunition_id, quantity FROM weapon_ammunition WHERE weapon_id=@wid";
                MySqlCommand cmd2 = new MySqlCommand(q2, conn);
                cmd2.Parameters.AddWithValue("@wid", weaponId);
                var map = new Dictionary<int, int>();
                using (var r2 = cmd2.ExecuteReader())
                {
                    while (r2.Read())
                    {
                        map[Convert.ToInt32(r2["ammunition_id"])] = Convert.ToInt32(r2["quantity"]);
                    }
                }
                foreach (var pair in ammoControls)
                {
                    if (map.ContainsKey(pair.ammoId)) pair.qtyBox.Text = map[pair.ammoId].ToString();
                    else pair.qtyBox.Text = "0";
                }
            }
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
                if (weaponId == 0)
                {
                    string q = "INSERT INTO weapons (name, type, caliber) VALUES (@name, @type, @caliber)";
                    MySqlCommand cmd = new MySqlCommand(q, conn);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@type", type);
                    cmd.Parameters.AddWithValue("@caliber", caliber);
                    cmd.ExecuteNonQuery();
                    int newId = (int)cmd.LastInsertedId;
                    SaveWeaponAmmo(newId, conn);
                }
                else
                {
                    string q = "UPDATE weapons SET name=@name, type=@type, caliber=@caliber WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(q, conn);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@type", type);
                    cmd.Parameters.AddWithValue("@caliber", caliber);
                    cmd.Parameters.AddWithValue("@id", weaponId);
                    cmd.ExecuteNonQuery();
                    SaveWeaponAmmo(weaponId, conn);
                }
            }

            WeaponEdited?.Invoke(this, EventArgs.Empty);
            Close();
        }

        private void SaveWeaponAmmo(int wid, MySqlConnection conn)
        {
            // Видалити старі записи для цієї зброї
            string del = "DELETE FROM weapon_ammunition WHERE weapon_id=@wid";
            MySqlCommand delCmd = new MySqlCommand(del, conn);
            delCmd.Parameters.AddWithValue("@wid", wid);
            delCmd.ExecuteNonQuery();

            // Додати нові (ті, де qty > 0)
            string ins = "INSERT INTO weapon_ammunition (weapon_id, ammunition_id, quantity) VALUES (@wid, @aid, @qty)";
            foreach (var pair in ammoControls)
            {
                if (int.TryParse(pair.qtyBox.Text.Trim(), out int qty) && qty > 0)
                {
                    MySqlCommand icmd = new MySqlCommand(ins, conn);
                    icmd.Parameters.AddWithValue("@wid", wid);
                    icmd.Parameters.AddWithValue("@aid", pair.ammoId);
                    icmd.Parameters.AddWithValue("@qty", qty);
                    icmd.ExecuteNonQuery();
                }
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}