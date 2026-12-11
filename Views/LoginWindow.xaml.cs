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
using MySql.Data.MySqlClient;
namespace Demo1.Views
{
    /// <summary>
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private string connString = "server=localhost; port=3306; database=rental; user=root; password=root;";
        private int attempts = 0;
        private List<int> correctOrder = new List<int> { 1, 2, 3, 4 };
        public LoginWindow()
        {
            InitializeComponent();
            GeneratePuzzle();
        }
        private void GeneratePuzzle()
        {
            ugPuzzle.Children.Clear();
            Random rnd = new Random();
            List<int> shuffled = correctOrder.OrderBy(x => rnd.Next()).ToList();
            foreach (int id in shuffled)
            {
                Image img = new Image();
                img.Source = new BitmapImage(new Uri($"/Resources/{id}.jpg", UriKind.Relative));
                img.Tag = id;
                img.Stretch = Stretch.Fill;
                img.Margin = new Thickness(2);
                img.MouseDown += Image_Click;
                ugPuzzle.Children.Add(img);
            }
        }
        private void Image_Click(object sender, MouseButtonEventArgs e)
        { 
            Image clicked = (Image)sender;
            int currentIndex = ugPuzzle.Children.IndexOf(clicked);
            if(currentIndex>0)
            {
                UIElement firstElement = ugPuzzle.Children[0];
                ugPuzzle.Children.RemoveAt(currentIndex);
                ugPuzzle.Children.RemoveAt(0);
                ugPuzzle.Children.Insert(0, clicked);
                ugPuzzle.Children.Insert(currentIndex, firstElement);
            }

        }
        private bool IsPuzzleSolved()
        {
            for (int i = 0; i < ugPuzzle.Children.Count; i++)
            {
                Image img = (Image)ugPuzzle.Children[i];
                if ((int)img.Tag != correctOrder[i]) return false;
            }
            return true;
        }
        private void BtnSignIn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(tbLogin.Text) || string.IsNullOrEmpty(tbPassword.Password))
            {
                MessageBox.Show("Заполните все поля!","Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();
                    string sql = "select role, is_blocked from user where login = @l and password = @p";
                    MySqlCommand cmd = new MySqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@l", tbLogin.Text);
                    cmd.Parameters.AddWithValue("@p", tbPassword.Password);
                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            bool isBlocked = reader.GetBoolean("is_blocked");
                            if (isBlocked)
                            {
                                MessageBox.Show("Вы заблокированы. Обратитесь к администратору", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                                return;
                            }
                            if (!IsPuzzleSolved())
                            {
                                LoginFailedAction();
                                return;
                            }
                            string role = reader.GetString("role");
                            MessageBox.Show("Вы успешно авторизовались", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                            attempts = 0;

                            if (role == "Администратор")
                            {
                                AdminWindow aw = new AdminWindow();
                                aw.Show();
                                this.Close();
                            }
                        }
                        else
                        {
                            MessageBox.Show("Вы ввели неверный логин или пароль. Пожалуйста проверьте ещё раз введенные данные", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Stop);
                            LoginFailedAction();
                        }
                    }
                }
            }
            catch (Exception ex)
            { 
                MessageBox.Show("Ошибка БД: " + ex.Message, "Критическая ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void LoginFailedAction()
        {
            attempts++; 
            GeneratePuzzle();

            if (attempts >= 3)
            {
                SetUserBlocked(tbLogin.Text);
                MessageBox.Show("Вы заблокированы. Обратитесь к администратору", "Блокировка", MessageBoxButton.OK, MessageBoxImage.Stop);
            }
        }

        private void SetUserBlocked(string login)
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(connString))
                {
                    con.Open();
                    string sql = "update user set is_blocked = 1 where login = @l";
                    MySqlCommand cmd = new MySqlCommand(sql, con);
                    cmd.Parameters.AddWithValue("@l", login);
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }
    }
}
