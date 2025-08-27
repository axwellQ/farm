using Npgsql;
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

namespace Kursferm
{
    public partial class AddEditClientSupplierWindow : Window
    {
        private readonly string _connectionString = "Server=localhost;Port=5432;Username=postgres;Password=123;Database=Farm";
        private int? _clientSupplierId;

        public AddEditClientSupplierWindow()
        {
            InitializeComponent();
            _clientSupplierId = null;
            TypeComboBox.SelectedIndex = 0;
        }

        public AddEditClientSupplierWindow(int clientSupplierId)
        {
            InitializeComponent();
            _clientSupplierId = clientSupplierId;
            LoadClientSupplierData();
        }

        private void LoadClientSupplierData()
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                try
                {
                    connection.Open();
                    var query = "SELECT company_name, type, contact_phone, email FROM clients_suppliers WHERE id = @id";
                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", _clientSupplierId.Value);
                        var reader = command.ExecuteReader();
                        if (reader.Read())
                        {
                            CompanyNameTextBox.Text = reader.GetString(0);
                            string type = reader.GetString(1);
                            TypeComboBox.SelectedItem = TypeComboBox.Items.Cast<ComboBoxItem>()
                                .FirstOrDefault(item => ((ComboBoxItem)item).Content.ToString() == type);
                            PhoneTextBox.Text = reader.GetString(2);
                            EmailTextBox.Text = reader.GetString(3);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        

        private void Close(object sender, RoutedEventArgs e)
        {
            this.Close();

        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string companyName = CompanyNameTextBox.Text;
            string type = ((ComboBoxItem)TypeComboBox.SelectedItem).Content.ToString();
            string phone = PhoneTextBox.Text;
            string email = EmailTextBox.Text;

            if (string.IsNullOrWhiteSpace(companyName) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Пожалуйста, заполните все поля.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();
                    string query;

                    if (_clientSupplierId.HasValue)
                    {
                        query = "UPDATE clients_suppliers SET company_name = @company_name, type = @type, contact_phone = @contact_phone, email = @email WHERE id = @id";
                    }
                    else
                    {
                        query = "INSERT INTO clients_suppliers (company_name, type, contact_phone, email) VALUES (@company_name, @type, @contact_phone, @email)";
                    }

                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@company_name", companyName);
                        command.Parameters.AddWithValue("@type", type);
                        command.Parameters.AddWithValue("@contact_phone", phone);
                        command.Parameters.AddWithValue("@email", email);

                        if (_clientSupplierId.HasValue)
                        {
                            command.Parameters.AddWithValue("@id", _clientSupplierId.Value);
                        }

                        command.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Данные сохранены успешно.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                this.DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}