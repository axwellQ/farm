using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using Npgsql;

namespace Kursferm
{
    public partial class MainWindow : Window
    {
        private readonly string _connectionString;

        public MainWindow()
        {
            InitializeComponent();
            _connectionString = "Host=localhost;Port=5432;Username=postgres;Password=123;Database=Farm";
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameTextBox.Text.Trim();
            string password = PasswordBox.Password.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите имя пользователя и пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (AuthenticateUser(username, password, out string role))
            {
                MessageBox.Show($"Добро пожаловать, {username}!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                // Используем switch для корректного определения ролей
                switch (role)
                {
                    case "admin":
                        new DashboardWindow().Show();
                        break;
                    case "accountant":
                        new AccountantWindow().Show();
                        break;
                    case "agronomist":
                        new AgronomistWindow().Show();
                        break;
                    case "vetdoctor":
                        new VeterinaryDoctorWindow().Show();
                        break;
                    default:
                        MessageBox.Show($"Неизвестная роль: {role}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        break;
                }

                this.Close();
            }
            else
            {
                MessageBox.Show("Неверное имя пользователя или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool AuthenticateUser(string username, string password, out string role)
        {
            role = string.Empty;
            string inputHash = ComputeSha256Hash(password);

            using (var connection = new NpgsqlConnection(_connectionString))
            {
                try
                {
                    connection.Open();
                    var query = "SELECT password_hash, role FROM userr WHERE username = @username";

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", username);

                        using (var reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string storedHash = reader.GetString(0);
                                role = reader.GetString(1);

                                // Сравниваем хеши без учета регистра
                                return storedHash.Equals(inputHash, StringComparison.OrdinalIgnoreCase);
                            }
                            else
                            {
                                MessageBox.Show($"Пользователь '{username}' не найден", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка подключения к базе данных:\n{ex.Message}", "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            return false;
        }

        private string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256Hash = SHA256.Create())
            {
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();

                foreach (byte b in bytes)
                {
                    builder.Append(b.ToString("x2")); // x2 гарантирует нижний регистр
                }
                return builder.ToString();
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}