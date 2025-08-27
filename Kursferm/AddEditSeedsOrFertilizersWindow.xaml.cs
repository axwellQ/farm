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
using Npgsql;

namespace Kursferm
{
    public partial class AddEditSeedsOrFertilizersWindow : Window
    {
        private readonly string _connectionString = "Server=localhost;Port=5432;Username=postgres;Password=123;Database=Farm";
        private int? _id;
        private List<string> _types = new List<string> { "Семена", "Удобрения" };

        public AddEditSeedsOrFertilizersWindow(int? id = null)
        {
            InitializeComponent();
            TypeComboBox.ItemsSource = _types;
            _id = id;
            if (_id.HasValue)
            {
                LoadData();
            }
        }

        // Загрузка данных для редактирования
        private void LoadData()
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                try
                {
                    connection.Open();
                    var query = "SELECT * FROM seeds_and_fertilizers WHERE id = @Id";
                    var command = new NpgsqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Id", _id.Value);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            NameTextBox.Text = reader["name"].ToString();
                            TypeComboBox.SelectedItem = reader["type"].ToString();
                            QuantityTextBox.Text = reader["quantity"].ToString();
                            DeliveryDateDatePicker.SelectedDate = reader.GetDateTime(reader.GetOrdinal("delivery_date"));
                            NotesTextBox.Text = reader["notes"].ToString();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Сохранение данных
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                try
                {
                    connection.Open();
                    var query = _id.HasValue ? "UPDATE seeds_and_fertilizers SET name = @Name, type = @Type, quantity = @Quantity, delivery_date = @DeliveryDate, notes = @Notes WHERE id = @Id" : "INSERT INTO seeds_and_fertilizers (name, type, quantity, delivery_date, notes) VALUES (@Name, @Type, @Quantity, @DeliveryDate, @Notes)";
                    var command = new NpgsqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Name", NameTextBox.Text);
                    command.Parameters.AddWithValue("@Type", TypeComboBox.SelectedItem.ToString());
                    command.Parameters.AddWithValue("@Quantity", QuantityTextBox.Text);
                    command.Parameters.AddWithValue("@DeliveryDate", DeliveryDateDatePicker.SelectedDate);
                    command.Parameters.AddWithValue("@Notes", NotesTextBox.Text);
                    if (_id.HasValue)
                    {
                        command.Parameters.AddWithValue("@Id", _id.Value);
                    }
                    command.ExecuteNonQuery();
                    MessageBox.Show("Данные сохранены.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.DialogResult = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Отмена
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}