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

namespace Kursferm
{
    public partial class ClientsSuppliersWindow : Window
    {
        private readonly string _connectionString;

        public ClientsSuppliersWindow()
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
                    var query = @"
                SELECT 
                    id AS ""ID"", 
                    company_name AS ""Название компании"", 
                    type AS ""Тип"", 
                    contact_phone AS ""Телефон"", 
                    email AS ""Электронная почта"", 
                    services AS ""Услуги""
                FROM clients_suppliers 
                WHERE type = 'Клиент'";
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
            // Пример перехода на другое окно
            var previousWindow = new DashboardWindow(); // Замените "PreviousWindow" на имя вашего окна
           
            this.Close();  // Закрывает текущее окно
        }
        private void LoadSuppliers()
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                try
                {
                    connection.Open();
                    var query = @"
                SELECT 
                    id AS ""ID"", 
                    company_name AS ""Название компании"", 
                    type AS ""Тип"", 
                    contact_phone AS ""Телефон"", 
                    email AS ""Электронная почта"", 
                    products AS ""Товары""
                FROM clients_suppliers 
                WHERE type = 'Поставщик'";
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

        private void AddClient_Click(object sender, RoutedEventArgs e)
        {
            var addEditWindow = new AddEditClientSupplierWindow();
            if (addEditWindow.ShowDialog() == true)
            {
                LoadClients();
            }
        }

        private void EditClient_Click(object sender, RoutedEventArgs e)
        {
            if (ClientsDataGrid.SelectedItem is DataRowView selectedRow)
            {
                int clientId = Convert.ToInt32(selectedRow["ID"]);
                var addEditWindow = new AddEditClientSupplierWindow(clientId);
                if (addEditWindow.ShowDialog() == true)
                {
                    LoadClients();
                }
            }
            else
            {
                MessageBox.Show("Выберите клиента для редактирования.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

       

        private void DeleteClient_Click(object sender, RoutedEventArgs e)
        {
            DeleteEntity("Клиент", ClientsDataGrid, LoadClients);
        }

        private void AddSupplier_Click(object sender, RoutedEventArgs e)
        {
            var addEditWindow = new AddEditClientSupplierWindow();
            if (addEditWindow.ShowDialog() == true)
            {
                LoadSuppliers();
            }
        }

        private void EditSupplier_Click(object sender, RoutedEventArgs e)
        {
            if (SuppliersDataGrid.SelectedItem is DataRowView selectedRow)
            {
                int supplierId = Convert.ToInt32(selectedRow["ID"]);
                var addEditWindow = new AddEditClientSupplierWindow(supplierId);
                if (addEditWindow.ShowDialog() == true)
                {
                    LoadSuppliers();
                }
            }
            else
            {
                MessageBox.Show("Выберите поставщика для редактирования.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteSupplier_Click(object sender, RoutedEventArgs e)
        {
            DeleteEntity("Поставщик", SuppliersDataGrid, LoadSuppliers);
        }

        private void DeleteEntity(string entityType, DataGrid dataGrid, Action reloadAction)
        {
            if (dataGrid.SelectedItem is DataRowView selectedRow)
            {
                int id = Convert.ToInt32(selectedRow["id"]);
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    try
                    {
                        connection.Open();
                        var query = "DELETE FROM clients_suppliers WHERE id = @Id";
                        using (var command = new NpgsqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@Id", id);
                            command.ExecuteNonQuery();
                        }
                        MessageBox.Show($"{entityType} удалён.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        reloadAction();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}