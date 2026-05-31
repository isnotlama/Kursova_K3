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
    /// Логика взаимодействия для EditPersonnelWindow.xaml
    /// </summary>
    public partial class EditPersonnelWindow : Window
    {
        private readonly string connectionString;
        private readonly int personnelId;
        public event EventHandler PersonnelEdited;

        private List<(int id, CheckBox cb)> weaponCheckboxes = new List<(int, CheckBox)>();

        public EditPersonnelWindow(string connStr, int id)
        {
            InitializeComponent();
            connectionString = connStr;
            personnelId = id;
            LoadWeaponsList();
            if (personnelId != 0) LoadData();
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

        private void LoadData()
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string q = "SELECT surname, name, patronymic, age, rank, phone, personal_number, specialty FROM personnel WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@id", personnelId);
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        SurnameBox.Text = r["surname"].ToString();
                        NameBox.Text = r["name"].ToString();
                        PatronymicBox.Text = r["patronymic"].ToString();
                        AgeBox.Text = r["age"].ToString();
                        PhoneBox.Text = r["phone"]?.ToString();
                        PersonalNumberBox.Text = r["personal_number"]?.ToString();
                        SpecialtyBox.Text = r["specialty"]?.ToString();

                        string rank = r["rank"].ToString();
                        foreach (ComboBoxItem it in RankBox.Items)
                        {
                            if (it.Content.ToString() == rank) { RankBox.SelectedItem = it; break; }
                        }
                    }
                }

                // Завантажити прив'язану зброю і відмітити чекбокси
                string q3 = "SELECT weapon_id FROM personnel_weapons WHERE personnel_id=@pid";
                MySqlCommand cmd3 = new MySqlCommand(q3, conn);
                cmd3.Parameters.AddWithValue("@pid", personnelId);
                var linked = new HashSet<int>();
                using (var r3 = cmd3.ExecuteReader())
                {
                    while (r3.Read())
                    {
                        linked.Add(Convert.ToInt32(r3["weapon_id"]));
                    }
                }
                foreach (var pair in weaponCheckboxes)
                {
                    if (linked.Contains(pair.id)) pair.cb.IsChecked = true;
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
                string q = "UPDATE personnel SET surname=@s, name=@n, patronymic=@p, age=@a, rank=@r, phone=@phone, personal_number=@pnum, specialty=@spec WHERE id=@id";
                MySqlCommand cmd = new MySqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@s", surname);
                cmd.Parameters.AddWithValue("@n", name);
                cmd.Parameters.AddWithValue("@p", patronymic);
                cmd.Parameters.AddWithValue("@a", age);
                cmd.Parameters.AddWithValue("@r", rank);
                cmd.Parameters.AddWithValue("@phone", phone);
                cmd.Parameters.AddWithValue("@pnum", personalNumber);
                cmd.Parameters.AddWithValue("@spec", specialty);
                cmd.Parameters.AddWithValue("@id", personnelId);
                cmd.ExecuteNonQuery();

                // Оновити прив'язки зброї
                SaveWeaponLinks(personnelId, conn);
            }

            PersonnelEdited?.Invoke(this, EventArgs.Empty);
            Close();
        }

        private void SaveWeaponLinks(int pid, MySqlConnection conn)
        {
            string del = "DELETE FROM personnel_weapons WHERE personnel_id=@pid";
            MySqlCommand delCmd = new MySqlCommand(del, conn);
            delCmd.Parameters.AddWithValue("@pid", pid);
            delCmd.ExecuteNonQuery();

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
