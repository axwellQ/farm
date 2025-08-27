using Npgsql;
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

namespace Kursferm.Бухгалтер
{
    /// <summary>
    /// Логика взаимодействия для ClientSupplierWindow.xaml
    /// </summary>
    public partial class ClientSupplierWindow : Window
    {
        private readonly string _connectionString;

        public ClientSupplierWindow()
        {
            InitializeComponent();
            _connectionString = "Server=localhost;Port=5432;Username=postgres;Password=123;Database=Farm";
            LoadClients();
            LoadSuppliers();
        }

        private void LoadClients()
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                try
                {
                    connection.Open();
                    var query = "SELECT id AS \"ID\", company_name AS \"Название компании\", type AS \"Тип\", contact_phone AS \"Телефон\", email AS \"Электронная почта\" FROM clients_suppliers WHERE type = 'Клиент'";
                    var adapter = new NpgsqlDataAdapter(query, connection);
                    var dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    ClientsDataGrid.ItemsSource = dataTable.DefaultView;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки клиентов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            
            this.Close();  // Закрывает текущее окно
        }
        private void LoadSuppliers()
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                try
                {
                    connection.Open();
                    var query = "SELECT id AS \"ID\", company_name AS \"Название компании\", type AS \"Тип\", contact_phone AS \"Телефон\", email AS \"Электронная почта\" FROM clients_suppliers WHERE type = 'Поставщик'";
                    var adapter = new NpgsqlDataAdapter(query, connection);
                    var dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    SuppliersDataGrid.ItemsSource = dataTable.DefaultView;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
    }
}