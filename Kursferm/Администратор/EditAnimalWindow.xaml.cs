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
    /// <summary>
    /// Логика взаимодействия для EditAnimalWindow.xaml
    /// </summary>
    public partial class EditAnimalWindow : Window
    {
        private readonly string _connectionString;
        private readonly int? _animalId;

        // Конструктор для добавления нового животного
        public EditAnimalWindow(string connectionString, int? animalId = null)
        {
            InitializeComponent();
            _connectionString = connectionString;
            _animalId = animalId;

            if (_animalId.HasValue) // Редактирование
            {
                LoadAnimalDetails();
            }
        }

        // Метод для загрузки данных выбранного животного для редактирования
        private void LoadAnimalDetails()
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                var command = new NpgsqlCommand("SELECT name, type, age FROM animals WHERE id = @Id", connection);
                command.Parameters.AddWithValue("@Id", _animalId.Value);
                var reader = command.ExecuteReader();

                if (reader.Read())
                {
                    NameTextBox.Text = reader.GetString(0);
                    TypeTextBox.Text = reader.GetString(1);
                    AgeTextBox.Text = reader.GetInt32(2).ToString();
                }
            }
        }

        // Метод для сохранения данных животного (добавление или редактирование)
        private void SaveAnimalButton_Click(object sender, RoutedEventArgs e)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                NpgsqlCommand command;

                if (_animalId.HasValue) // Редактирование
                {
                    command = new NpgsqlCommand("UPDATE animals SET name = @Name, type = @Type, age = @Age WHERE id = @Id", connection);
                    command.Parameters.AddWithValue("@Id", _animalId.Value);
                }
                else // Добавление
                {
                    command = new NpgsqlCommand("INSERT INTO animals (name, type, age) VALUES (@Name, @Type, @Age)", connection);
                }

                command.Parameters.AddWithValue("@Name", NameTextBox.Text);
                command.Parameters.AddWithValue("@Type", TypeTextBox.Text);
                command.Parameters.AddWithValue("@Age", int.Parse(AgeTextBox.Text));

                command.ExecuteNonQuery();
            }

            MessageBox.Show("Данные сохранены.");
            Close();
        }
    }
}