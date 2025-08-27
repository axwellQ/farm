using System;
using System.Windows;
using Npgsql;

namespace Kursferm
{
    public partial class AddEditGrowthAndDevelopmentWindow : Window
    {
        private readonly string _connectionString = "Server=localhost;Port=5432;Username=postgres;Password=123;Database=Farm";
        private int? _id;
        private int _cropId;

        public AddEditGrowthAndDevelopmentWindow(int cropId)
        {
            InitializeComponent();
            _cropId = cropId;
        }

        public AddEditGrowthAndDevelopmentWindow(int id, int cropId)
        {
            InitializeComponent();
            _id = id;
            _cropId = cropId;
            LoadData();
        }

        // Загрузка данных для редактирования
        private void LoadData()
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                try
                {
                    connection.Open();
                    var query = "SELECT * FROM growth_and_development WHERE id = @Id";
                    var command = new NpgsqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Id", _id.Value);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            GrowthStageTextBox.Text = reader["growth_stage"].ToString();
                            CheckDateDatePicker.SelectedDate = reader.GetDateTime(reader.GetOrdinal("check_date"));
                            NotesTextBox.Text = reader.IsDBNull(reader.GetOrdinal("notes")) ? null : reader.GetString(reader.GetOrdinal("notes"));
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
                    var query = _id.HasValue ?
                        "UPDATE growth_and_development SET growth_stage = @GrowthStage, check_date = @CheckDate, notes = @Notes WHERE id = @Id" :
                        "INSERT INTO growth_and_development (crop_id, growth_stage, check_date, notes) VALUES (@CropId, @GrowthStage, @CheckDate, @Notes)";
                    var command = new NpgsqlCommand(query, connection);
                    command.Parameters.AddWithValue("@GrowthStage", GrowthStageTextBox.Text);
                    command.Parameters.AddWithValue("@CheckDate", CheckDateDatePicker.SelectedDate);
                    command.Parameters.AddWithValue("@Notes", NotesTextBox.Text);
                    if (_id.HasValue)
                    {
                        command.Parameters.AddWithValue("@Id", _id.Value);
                    }
                    else
                    {
                        command.Parameters.AddWithValue("@CropId", _cropId);
                    }
                    command.ExecuteNonQuery();
                    MessageBox.Show("Запись сохранена.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    this.DialogResult = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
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