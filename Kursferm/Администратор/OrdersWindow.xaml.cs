using DocumentFormat.OpenXml.Office2010.Excel;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net.NetworkInformation;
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
    public partial class OrdersWindow : Window
    {
        private readonly string _connectionString;

        public OrdersWindow()
        {
            InitializeComponent();
            _connectionString = "Server=localhost;Port=5432;Username=postgres;Password=123;Database=Farm";
            LoadOrders();
        }

       private void LoadOrders()
{
    // Создание подключения к базе данных PostgreSQL
    using (var connection = new NpgsqlConnection(_connectionString))
    {
        try
        {
            // Открытие подключения
            connection.Open();

            // SQL-запрос для получения данных из таблицы orderss
            var query = @"
              SELECT 
    id AS ID, 
    crop_id AS ID_Культуры, 
    order_date AS Дата_заказа, 
    quantity AS Количество, 
    customer_name AS Имя_заказчика, 
    delivery_date AS Дата_доставки, 
    status AS Статус, 
    notes AS Примечания
FROM orderss";


            // Использование NpgsqlDataAdapter для выполнения запроса и получения данных
            var adapter = new NpgsqlDataAdapter(query, connection);

            // Создание DataTable для хранения данных
            var dataTable = new DataTable();

            // Заполнение DataTable данными из запроса
            adapter.Fill(dataTable);

            // Привязка данных к DataGrid
            OrdersDataGrid.ItemsSource = dataTable.DefaultView;
        }
        catch (Exception ex)
        {
            // Обработка ошибок и отображение сообщения пользователю
            MessageBox.Show($"Ошибка загрузки заказов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}


        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var previousWindow = new DashboardWindow();
            previousWindow.Show();
            this.Close();
        }

        private void AddOrder_Click(object sender, RoutedEventArgs e)
        {
            var addEditWindow = new AddEditOrderWindow();
            if (addEditWindow.ShowDialog() == true)
            {
                LoadOrders();
            }
        }

        private void EditOrder_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem is DataRowView selectedRow)
            {
                int orderId = Convert.ToInt32(selectedRow["ID"]);
                var addEditWindow = new AddEditOrderWindow(orderId);
                if (addEditWindow.ShowDialog() == true)
                {
                    LoadOrders();
                }
            }
            else
            {
                MessageBox.Show("Выберите заказ для редактирования.");
            }
        }

        private void DeleteOrder_Click(object sender, RoutedEventArgs e)
        {
            if (OrdersDataGrid.SelectedItem is DataRowView selectedRow)
            {
                int orderId = Convert.ToInt32(selectedRow["ID"]);
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    try
                    {
                        connection.Open();
                        var query = "DELETE FROM orderss WHERE id = @Id";
                        using (var command = new NpgsqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@Id", orderId);
                            command.ExecuteNonQuery();
                        }
                        MessageBox.Show("Заказ удалён.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadOrders();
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
