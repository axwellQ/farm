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
    public partial class AddEditOrderWindow : Window
    {
        private readonly string _connectionString;
        private readonly int? _orderId;

        public AddEditOrderWindow(int? orderId = null)
        {
            InitializeComponent();
            _connectionString = "Server=localhost;Port=5432;Username=postgres;Password=123;Database=Farm";
            _orderId = orderId;

            if (_orderId.HasValue)
            {
                LoadOrderDetails();
            }
        }

        private void LoadOrderDetails()
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                var command = new NpgsqlCommand("SELECT * FROM orderss WHERE id = @Id", connection);
                command.Parameters.AddWithValue("@Id", _orderId.Value);
                var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    // Заполняем форму данными из базы
                    CropIdTextBox.Text = reader["crop_id"].ToString();
                    OrderDatePicker.SelectedDate = Convert.ToDateTime(reader["order_date"]);
                    QuantityTextBox.Text = reader["quantity"].ToString();
                    CustomerNameTextBox.Text = reader["customer_name"].ToString();
                    DeliveryDatePicker.SelectedDate = reader["delivery_date"] != DBNull.Value ? Convert.ToDateTime(reader["delivery_date"]) : (DateTime?)null;
                    OrderStatusComboBox.SelectedItem = reader["status"].ToString();
                }
            }
        }

        private void SaveOrderButton_Click(object sender, RoutedEventArgs e)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                NpgsqlCommand command;

                if (_orderId.HasValue)  // Редактирование заказа
                {
                    command = new NpgsqlCommand("UPDATE orderss SET crop_id = @CropId, order_date = @OrderDate, quantity = @Quantity, customer_name = @CustomerName, delivery_date = @DeliveryDate, status = @Status WHERE id = @Id", connection);
                    command.Parameters.AddWithValue("@Id", _orderId.Value);
                }
                else  // Добавление нового заказа
                {
                    command = new NpgsqlCommand("INSERT INTO orderss (crop_id, order_date, quantity, customer_name, delivery_date, status) VALUES (@CropId, @OrderDate, @Quantity, @CustomerName, @DeliveryDate, @Status)", connection);
                }

                command.Parameters.AddWithValue("@CropId", Convert.ToInt32(CropIdTextBox.Text));  // Преобразуем значение в Int
                command.Parameters.AddWithValue("@OrderDate", OrderDatePicker.SelectedDate);
                command.Parameters.AddWithValue("@Quantity", Convert.ToDecimal(QuantityTextBox.Text));  // Преобразуем в число
                command.Parameters.AddWithValue("@CustomerName", CustomerNameTextBox.Text);
                command.Parameters.AddWithValue("@DeliveryDate", DeliveryDatePicker.SelectedDate.HasValue ? (object)DeliveryDatePicker.SelectedDate.Value : DBNull.Value);
                command.Parameters.AddWithValue("@Status", ((ComboBoxItem)OrderStatusComboBox.SelectedItem).Content.ToString());

                command.ExecuteNonQuery();
            }

            MessageBox.Show("Данные сохранены.");
            Close();
        }

        private void Close(object sender, RoutedEventArgs e)
        {
            this.Close();

        }
    }
}