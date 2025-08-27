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
using static Kursferm.Бухгалтер.AnimalWindow;

namespace Kursferm
{
    public partial class AddEditAnimalWindow : Window
    {
        private readonly string _connectionString;
        private readonly int? _animalId;

        public AddEditAnimalWindow(string connectionString, int? animalId = null)
        {
            InitializeComponent();
            _connectionString = connectionString;
            _animalId = animalId;

            if (_animalId.HasValue)
            {
                LoadAnimalDetails();
                AnimalIdTextBox.IsEnabled = false;
            }
        }

        private void LoadAnimalDetails()
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                var query = "SELECT * FROM animals WHERE chip_id = @id";
                var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", _animalId);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        AnimalIdTextBox.Text = reader["chip_id"].ToString();
                        AnimalTypeTextBox.Text = reader["animal_type"].ToString();
                        AgeTextBox.Text = reader["age"].ToString();
                        GenderComboBox.Text = reader["gender"].ToString();
                        BreedTextBox.Text = reader["breed"].ToString();
                        ColorTextBox.Text = reader["color"].ToString();
                        HealthTextBox.Text = reader["health_status"].ToString();
                        DateChippedPicker.SelectedDate = DateTime.Parse(reader["date_chipped"].ToString());
                        NotesTextBox.Text = reader["notes"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("Запись не найдена!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(AnimalIdTextBox.Text) ||
                string.IsNullOrWhiteSpace(AnimalTypeTextBox.Text) ||
                string.IsNullOrWhiteSpace(AgeTextBox.Text) ||
                GenderComboBox.SelectedItem == null ||
                DateChippedPicker.SelectedDate == null)
            {
                MessageBox.Show("Заполните обязательные поля.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                string query;

                if (_animalId.HasValue)
                {
                    query = "UPDATE animals SET animal_type = @type, age = @age, gender = @gender::gender, breed = @breed, color = @color, health_status = @health, date_chipped = @date, notes = @notes WHERE chip_id = @id";
                }
                else
                {
                    query = "INSERT INTO animals (chip_id, animal_type, age, gender, breed, color, health_status, date_chipped, notes) VALUES (@id, @type, @age, @gender::gender, @breed, @color, @health, @date, @notes)";
                }

                var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", int.Parse(AnimalIdTextBox.Text));
                command.Parameters.AddWithValue("@type", AnimalTypeTextBox.Text);
                command.Parameters.AddWithValue("@age", int.Parse(AgeTextBox.Text));
                command.Parameters.AddWithValue("@gender", ((ComboBoxItem)GenderComboBox.SelectedItem).Content.ToString());
                command.Parameters.AddWithValue("@breed", BreedTextBox.Text ?? string.Empty);
                command.Parameters.AddWithValue("@color", ColorTextBox.Text ?? string.Empty);
                command.Parameters.AddWithValue("@health", HealthTextBox.Text ?? string.Empty);
                command.Parameters.AddWithValue("@date", DateChippedPicker.SelectedDate.Value);
                command.Parameters.AddWithValue("@notes", NotesTextBox.Text ?? string.Empty);

                command.ExecuteNonQuery();
            }

            DialogResult = true;
            Close();
        }

        private void Close(object sender, RoutedEventArgs e)
        {
            var animalsWindow = new AnimalsWindow();
            this.Close();
        }
    }
}
