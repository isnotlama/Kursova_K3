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
    /// Логика взаимодействия для ViewPersonnelWindow.xaml
    /// </summary>
    public partial class ViewPersonnelWindow : Window
    {
        private readonly string connectionString;
        private readonly int personnelId;

        public ViewPersonnelWindow(string connStr, int id)
        {
            InitializeComponent();
            connectionString = connStr;
            personnelId = id;
            LoadData();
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
                        string fullName = $"{r["surname"]} {r["name"]} {r["patronymic"]} ({r["age"]} р.)";
                        NameText.Text = fullName;
                        RankText.Text = $"Звання: {r["rank"]}";
                        PhoneText.Text = $"Телефон: {r["phone"]}";
                        PersonalNumberText.Text = $"Особовий номер: {r["personal_number"]}";
                        SpecialtyText.Text = $"Спеціальність: {r["specialty"]}";
                    }
                }

                // Завантажити прив'язану зброю та кількість боєприпасів для кожної
                string q2 = @"
                    SELECT w.id, w.name, w.type, w.caliber, IFNULL(wa.quantity,0) AS ammo_qty, a.type AS ammo_type
                    FROM weapons w
                    JOIN personnel_weapons pw ON pw.weapon_id = w.id
                    LEFT JOIN weapon_ammunition wa ON wa.weapon_id = w.id
                    LEFT JOIN ammunition a ON a.id = wa.ammunition_id
                    WHERE pw.personnel_id = @pid
                    ORDER BY w.name";
                MySqlCommand cmd2 = new MySqlCommand(q2, conn);
                cmd2.Parameters.AddWithValue("@pid", personnelId);
                using (var r2 = cmd2.ExecuteReader())
                {
                    LinkedWeaponsPanel.Children.Clear();
                    while (r2.Read())
                    {
                        string wname = r2["name"].ToString();
                        string wtype = r2["type"].ToString();
                        string wcal = r2["caliber"].ToString();
                        int ammoQty = Convert.ToInt32(r2["ammo_qty"]);
                        string ammoType = r2["ammo_type"]?.ToString();
                        string ammoInfo = ammoType != null ? $" - {ammoQty} шт. ({ammoType})" : $" - {ammoQty} шт.";
                        var tb = new TextBlock { Text = $"{wname} ({wtype}, {wcal}){ammoInfo}", Margin = new Thickness(3) };
                        LinkedWeaponsPanel.Children.Add(tb);
                    }
                }
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e) => Close();
    }
}
