using System;
using System.Linq;
using System.Windows;
using RPM21.Models;

namespace RPM21
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string login = LoginBox.Text.Trim();
                string password = PasswordBox.Password;

                if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Введите логин и пароль");
                    return;
                }

                using (var context = new WarehouseDbContext())
                {
                    var user = context.Users.FirstOrDefault(u => u.Login == login && u.Password == password);

                    if (user == null)
                    {
                        MessageBox.Show("Неверный логин или пароль");
                        return;
                    }

                    AuthService.CurrentUser = user;
                }

                var mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка входа: {ex.Message}");
            }
        }

        private void GuestButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var context = new WarehouseDbContext())
                {
                    var guest = context.Users.FirstOrDefault(u => u.Role == "Guest");

                    if (guest == null)
                    {
                        guest = new User { Id = 0, Login = "guest", FullName = "Гость", Role = "Guest" };
                    }

                    AuthService.CurrentUser = guest;
                }

                var mainWindow = new MainWindow();
                mainWindow.Show();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка входа: {ex.Message}");
            }
        }
    }
}