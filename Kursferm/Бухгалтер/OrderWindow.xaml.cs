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
    public partial class OrderWindow : Window
    {
        private readonly string _connectionString;

        public OrderWindow()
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

            this.Close();
        }
    }
}
