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
    /// Логика взаимодействия для AddPersonnelWindow.xaml
    /// </summary>
    public partial class AddPersonnelWindow : Window
    {
        private readonly string connectionString;
        public event EventHandler PersonnelAdded;

        // список чекбоксів для прив'язки зброї
        private List<(int id, CheckBox cb)> weaponCheckboxes = new List<(int, CheckBox)>();

        public AddPersonnelWindow(string connStr)
        {
            InitializeComponent();
            connectionString = connStr;
            LoadWeaponsList();
        }

        private void LoadWeaponsList()
        {
            WeaponsCheckPanel.Children.Clear();
            weaponCheckboxes.Clear();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string q = "SELECT id, name, type, caliber FROM weapons ORDER BY name";
                MySqlCommand cmd = new MySqlCommand(q, conn);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        int id = Convert.ToInt32(r["id"]);
                        string name = r["name"].ToString();
                        string type = r["type"].ToString();
                        string caliber = r["caliber"].ToString();
                        var cb = new CheckBox { Content = $"{name} ({type}, {caliber})", Margin = new Thickness(3) };
                        WeaponsCheckPanel.Children.Add(cb);
                        weaponCheckboxes.Add((id, cb));
                    }
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string surname = SurnameBox.Text.Trim();
            string name = NameBox.Text.Trim();
            string patronymic = PatronymicBox.Text.Trim();
            if (!int.TryParse(AgeBox.Text.Trim(), out int age))
            {
                MessageBox.Show("Введіть коректний вік.");
                return;
            }
            string rank = (RankBox.SelectedItem as ComboBoxItem)?.Content.ToString();
            string phone = PhoneBox.Text.Trim();
            string personalNumber = PersonalNumberBox.Text.Trim();
            string specialty = SpecialtyBox.Text.Trim();

            if (string.IsNullOrEmpty(surname) || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(rank))
            {
                MessageBox.Show("Заповніть обов'язкові поля (фамілія, ім'я, звання).");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string q = "INSERT INTO personnel (surname, name, patronymic, age, rank, phone, personal_number, specialty) " +
                           "VALUES (@s, @n, @p, @a, @r, @phone, @pnum, @spec)";
                MySqlCommand cmd = new MySqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@s", surname);
                cmd.Parameters.AddWithValue("@n", name);
                cmd.Parameters.AddWithValue("@p", patronymic);
                cmd.Parameters.AddWithValue("@a", age);
                cmd.Parameters.AddWithValue("@r", rank);
                cmd.Parameters.AddWithValue("@phone", phone);
                cmd.Parameters.AddWithValue("@pnum", personalNumber);
                cmd.Parameters.AddWithValue("@spec", specialty);
                cmd.ExecuteNonQuery();

                long newId = cmd.LastInsertedId;
                if (newId > 0)
                {
                    SaveWeaponLinks((int)newId, conn);
                }
            }

            PersonnelAdded?.Invoke(this, EventArgs.Empty);
            Close();
        }

        private void SaveWeaponLinks(int pid, MySqlConnection conn)
        {
            if (weaponCheckboxes.Count == 0) return;

            string ins = "INSERT IGNORE INTO personnel_weapons (personnel_id, weapon_id) VALUES (@pid, @wid)";
            foreach (var pair in weaponCheckboxes)
            {
                if (pair.cb.IsChecked == true)
                {
                    MySqlCommand icmd = new MySqlCommand(ins, conn);
                    icmd.Parameters.AddWithValue("@pid", pid);
                    icmd.Parameters.AddWithValue("@wid", pair.id);
                    icmd.ExecuteNonQuery();
                }
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}
