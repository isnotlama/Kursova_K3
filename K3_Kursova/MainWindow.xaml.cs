using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace K3_Kursova
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Налаштуй connectionString під свій MAMP (порт, пароль)
        private string connectionString = "server=127.0.0.1;port=3306;user=root;password=root;database=militarydb;";

        public MainWindow()
        {
            InitializeComponent();
            LoadPersonnel();
            LoadProperty("Вогнепальна зброя");
            LoadVehicles();
        }

        #region Personnel
        private void LoadPersonnel()
        {
            PersonnelList.Items.Clear();
            int count = 0;
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT id, surname, name, patronymic, age, rank FROM personnel " +
                               "ORDER BY FIELD(rank, 'Лейтенант','Мол. Лейтенант','Ст. Сержант','Сержант','Мол. Сержант','Капрал','Солдат'), surname, name";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = Convert.ToInt32(reader["id"]);
                        string line = $"{reader["surname"]} {reader["name"]} {reader["patronymic"]} {reader["age"]} {reader["rank"]}";
                        var item = new ListBoxItem { Content = line, Tag = id };
                        PersonnelList.Items.Add(item);
                        count++;
                    }
                }
            }
            PersonnelCountText.Text = $"Загальна кількість особового складу: {count}";
        }

        private void AddPersonnel_Click(object sender, RoutedEventArgs e)
        {
            var wnd = new AddPersonnelWindow(connectionString) { Owner = this };
            wnd.PersonnelAdded += (s, ev) => LoadPersonnel();
            wnd.ShowDialog();
        }

        private void EditPersonnel_Click(object sender, RoutedEventArgs e)
        {
            if (PersonnelList.SelectedItem is ListBoxItem item)
            {
                int id = (int)item.Tag;
                var wnd = new EditPersonnelWindow(connectionString, id) { Owner = this };
                wnd.PersonnelEdited += (s, ev) => LoadPersonnel();
                wnd.ShowDialog();
            }
            else MessageBox.Show("Оберіть військовослужбовця для редагування.");
        }

        private void DeletePersonnel_Click(object sender, RoutedEventArgs e)
        {
            if (PersonnelList.SelectedItem is ListBoxItem item)
            {
                int id = (int)item.Tag;
                var res = MessageBox.Show("Видалити обраного військовослужбовця?", "Підтвердження", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (res == MessageBoxResult.Yes)
                {
                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();
                        string q = "DELETE FROM personnel WHERE id=@id";
                        MySqlCommand cmd = new MySqlCommand(q, conn);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                    LoadPersonnel();
                }
            }
            else MessageBox.Show("Оберіть військовослужбовця для видалення.");
        }
        private void PersonnelList_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (PersonnelList.SelectedItem is ListBoxItem item)
            {
                int id = (int)item.Tag;
                var wnd = new ViewPersonnelWindow(connectionString, id) { Owner = this };
                wnd.ShowDialog();
            }
        }
        #endregion

        #region Property (weapons, food, medicine)
        private string currentProperty = "Вогнепальна зброя";

        private void PropertyMenu_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PropertyMenu.SelectedItem is ComboBoxItem cbi)
            {
                currentProperty = cbi.Content.ToString();
                LoadProperty(currentProperty);
            }
        }

        private void LoadProperty(string property)
        {

            if (PropertyList == null) // додатковий захист
            {
                Debug.WriteLine("PropertyList is null");
                return;
            }

            PropertyList.Items.Clear();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                if (property == "Вогнепальна зброя")
                {
                    // Для кожної зброї перевіряємо чи прив'язана до будь-якого personnel (щоб позначити *)
                    string q = "SELECT w.id, w.name, w.type, w.caliber, " +
                               "(SELECT COUNT(*) FROM personnel_weapons pw WHERE pw.weapon_id = w.id) AS linkedCount " +
                               "FROM weapons w ORDER BY w.name";
                    MySqlCommand cmd = new MySqlCommand(q, conn);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            int id = Convert.ToInt32(r["id"]);
                            int linked = Convert.ToInt32(r["linkedCount"]);
                            string star = linked > 0 ? "*" : "";
                            string line = $"Назва: {r["name"]}  Тип: {r["type"]}  Калібр: {r["caliber"]} {star}";
                            PropertyList.Items.Add(new ListBoxItem { Content = line, Tag = id });
                        }
                    }
                }
                else if (property == "Харчова продукція")
                {
                    string q = "SELECT id, name, quantity FROM food ORDER BY quantity DESC";
                    MySqlCommand cmd = new MySqlCommand(q, conn);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            int id = Convert.ToInt32(r["id"]);
                            string line = $"Назва: {r["name"]}  Кількість: {r["quantity"]}";
                            PropertyList.Items.Add(new ListBoxItem { Content = line, Tag = id });
                        }
                    }
                }
                else if (property == "Медикаменти")
                {
                    string q = "SELECT id, name, quantity FROM medicine ORDER BY quantity DESC";
                    MySqlCommand cmd = new MySqlCommand(q, conn);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            int id = Convert.ToInt32(r["id"]);
                            string line = $"Назва: {r["name"]}  Кількість: {r["quantity"]}";
                            PropertyList.Items.Add(new ListBoxItem { Content = line, Tag = id });
                        }
                    }
                }
                else if (property == "Боєприпаси")
                {
                    string q = "SELECT id, type, quantity FROM ammunition ORDER BY type";
                    MySqlCommand cmd = new MySqlCommand(q, conn);
                    using (var r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            int id = Convert.ToInt32(r["id"]);
                            string line = $"Тип: {r["type"]}  Кількість: {r["quantity"]}";
                            PropertyList.Items.Add(new ListBoxItem { Content = line, Tag = id });
                        }
                    }
                }
            }
        }

        private void AddProperty_Click(object sender, RoutedEventArgs e)
        {
            if (currentProperty == "Вогнепальна зброя")
            {
                var wnd = new AddWeaponWindow(connectionString) { Owner = this };
                wnd.WeaponAdded += (s, ev) => LoadProperty(currentProperty);
                wnd.ShowDialog();
            }
            else if (currentProperty == "Харчова продукція")
            {
                var wnd = new AddFoodWindow(connectionString) { Owner = this };
                wnd.FoodAdded += (s, ev) => LoadProperty(currentProperty);
                wnd.ShowDialog();
            }
            else if (currentProperty == "Медикаменти")
            {
                var wnd = new AddMedicineWindow(connectionString) { Owner = this };
                wnd.MedicineAdded += (s, ev) => LoadProperty(currentProperty);
                wnd.ShowDialog();
            }
            else if (currentProperty == "Боєприпаси")
            {
                var wnd = new EditAmmunitionWindow(connectionString, 0) { Owner = this };
                wnd.AmmunitionEdited += (s, ev) => LoadProperty(currentProperty);
                wnd.ShowDialog();
            }
        }

        private void EditProperty_Click(object sender, RoutedEventArgs e)
        {
            if (PropertyList.SelectedItem is ListBoxItem item)
            {
                int id = (int)item.Tag;
                if (currentProperty == "Вогнепальна зброя")
                {
                    var wnd = new EditWeaponWindow(connectionString, id) { Owner = this };
                    wnd.WeaponEdited += (s, ev) => LoadProperty(currentProperty);
                    wnd.ShowDialog();
                }
                else if (currentProperty == "Харчова продукція")
                {
                    var wnd = new EditFoodWindow(connectionString, id) { Owner = this };
                    wnd.FoodEdited += (s, ev) => LoadProperty(currentProperty);
                    wnd.ShowDialog();
                }
                else if (currentProperty == "Медикаменти")
                {
                    var wnd = new EditMedicineWindow(connectionString, id) { Owner = this };
                    wnd.MedicineEdited += (s, ev) => LoadProperty(currentProperty);
                    wnd.ShowDialog();
                }
                else if (currentProperty == "Боєприпаси")
                {
                    var wnd = new EditAmmunitionWindow(connectionString, id) { Owner = this };
                    wnd.AmmunitionEdited += (s, ev) => LoadProperty(currentProperty);
                    wnd.ShowDialog();
                }
            }
            else MessageBox.Show("Оберіть елемент для редагування.");
        }

        private void DeleteProperty_Click(object sender, RoutedEventArgs e)
        {
            if (PropertyList.SelectedItem is ListBoxItem item)
            {
                int id = (int)item.Tag;
                var res = MessageBox.Show("Видалити обраний запис?", "Підтвердження", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (res == MessageBoxResult.Yes)
                {
                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();
                        string q = "";
                        if (currentProperty == "Вогнепальна зброя") q = "DELETE FROM weapons WHERE id=@id";
                        else if (currentProperty == "Харчова продукція") q = "DELETE FROM food WHERE id=@id";
                        else if (currentProperty == "Медикаменти") q = "DELETE FROM medicine WHERE id=@id";
                        else if (currentProperty == "Боєприпаси") q = "DELETE FROM ammunition WHERE id=@id";

                        if (!string.IsNullOrEmpty(q))
                        {
                            MySqlCommand cmd = new MySqlCommand(q, conn);
                            cmd.Parameters.AddWithValue("@id", id);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    LoadProperty(currentProperty);
                }
            }
            else MessageBox.Show("Оберіть запис для видалення.");
        }
        #endregion

        #region Vehicles (tech)
        private void LoadVehicles()
        {
            TechList.Items.Clear();
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string q = "SELECT id, type, name, quantity FROM vehicles ORDER BY type";
                MySqlCommand cmd = new MySqlCommand(q, conn);
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        int id = Convert.ToInt32(r["id"]);
                        string line = $"Тип: {r["type"]}  Назва: {r["name"]}  Кількість: {r["quantity"]}";
                        TechList.Items.Add(new ListBoxItem { Content = line, Tag = id });
                    }
                }
            }
        }

        private void AddTech_Click(object sender, RoutedEventArgs e)
        {
            var wnd = new EditVehicleWindow(connectionString, 0) { Owner = this };
            wnd.VehicleEdited += (s, ev) => LoadVehicles();
            wnd.ShowDialog();
        }

        private void EditTech_Click(object sender, RoutedEventArgs e)
        {
            if (TechList.SelectedItem is ListBoxItem item)
            {
                int id = (int)item.Tag;
                var wnd = new EditVehicleWindow(connectionString, id) { Owner = this };
                wnd.VehicleEdited += (s, ev) => LoadVehicles();
                wnd.ShowDialog();
            }
            else MessageBox.Show("Оберіть техніку для редагування.");
        }

        private void DeleteTech_Click(object sender, RoutedEventArgs e)
        {
            if (TechList.SelectedItem is ListBoxItem item)
            {
                int id = (int)item.Tag;
                var res = MessageBox.Show("Видалити обрану техніку?", "Підтвердження", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (res == MessageBoxResult.Yes)
                {
                    using (MySqlConnection conn = new MySqlConnection(connectionString))
                    {
                        conn.Open();
                        string q = "DELETE FROM vehicles WHERE id=@id";
                        MySqlCommand cmd = new MySqlCommand(q, conn);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                    LoadVehicles();
                }
            }
            else MessageBox.Show("Оберіть техніку для видалення.");
        }
        #endregion
    }
}
