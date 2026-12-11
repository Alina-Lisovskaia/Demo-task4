using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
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

namespace Demo1.Views
{
    /// <summary>
    /// Логика взаимодействия для AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        private string connectionString = "server=localhost;port=3306;database=rental;user=root;password=root;";

        private int selectedId = -1;

        public AdminWindow()
        {
            InitializeComponent();
            RefreshData();
        }
        private void RefreshData()
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();
                    string sql = "SELECT id_user, login, password, role, is_blocked FROM user";

                    MySqlDataAdapter adapter = new MySqlDataAdapter(sql, con);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);

                    dgUsers.ItemsSource = dt.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при загрузке данных: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DgUsers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgUsers.SelectedItem is DataRowView row)
            {
              
                selectedId = Convert.ToInt32(row["id_user"]);
                tbUserLogin.Text = row["login"].ToString();
                tbUserPassword.Text = row["password"].ToString();

        
                cbUserRole.Text = row["role"].ToString();

                chbIsBlocked.IsChecked = Convert.ToBoolean(row["is_blocked"]);
            }
        }


        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {

            if (string.IsNullOrWhiteSpace(tbUserLogin.Text) || string.IsNullOrWhiteSpace(tbUserPassword.Text))
            {
                MessageBox.Show("Введите логин или пароль!", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();


                    string checkSql = "SELECT COUNT(*) FROM user WHERE login = @l";
                    MySqlCommand checkCmd = new MySqlCommand(checkSql, con);
                    checkCmd.Parameters.AddWithValue("@l", tbUserLogin.Text);

                    if (Convert.ToInt32(checkCmd.ExecuteScalar()) > 0)
                    {
                        MessageBox.Show("Пользователь с указанным логином уже существует", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }


                    string sql = "INSERT INTO user (login, password, role, is_blocked) VALUES (@l, @p, @r, @b)";
                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@l", tbUserLogin.Text);
                    cmd.Parameters.AddWithValue("@p", tbUserPassword.Text);
                    cmd.Parameters.AddWithValue("@r", cbUserRole.Text); 
                    cmd.Parameters.AddWithValue("@b", chbIsBlocked.IsChecked == true ? 1 : 0);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Пользователь успешно добавлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    RefreshData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при добавлении: " + ex.Message);
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (selectedId == -1)
            {
                MessageBox.Show("Выберите пользователя в таблице!", "Внимание", MessageBoxButton.OK, MessageBoxImage.Exclamation);
                return;
            }

            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();
                    string sql = "UPDATE user SET login=@l, password=@p, role=@r, is_blocked=@b WHERE id_user=@id";
                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@l", tbUserLogin.Text);
                    cmd.Parameters.AddWithValue("@p", tbUserPassword.Text);
                    cmd.Parameters.AddWithValue("@r", cbUserRole.Text);
                    cmd.Parameters.AddWithValue("@b", chbIsBlocked.IsChecked == true ? 1 : 0);
                    cmd.Parameters.AddWithValue("@id", selectedId);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Данные пользователя обновлены", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    RefreshData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при обновлении: " + ex.Message);
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            RefreshData();
            tbUserLogin.Clear();
            tbUserPassword.Clear();
            selectedId = -1;
        }
    }
}
