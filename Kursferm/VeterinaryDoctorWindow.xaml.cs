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
using Npgsql;

namespace Kursferm
{
    public partial class VeterinaryDoctorWindow : Window
    {
        private readonly string _connectionString = "Server=localhost;Port=5432;Username=postgres;Password=123;Database=Farm";

        public VeterinaryDoctorWindow()
        {
            InitializeComponent();
            LoadAnimals();
        }

        // Загрузка данных о животных
        private void LoadAnimals(string filterQuery = "")
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                try
                {
                    connection.Open();
                    var query = new StringBuilder("SELECT * FROM animals");

                    if (!string.IsNullOrEmpty(filterQuery))
                    {
                        query.Append(" WHERE " + filterQuery);
                    }

                    var command = new NpgsqlCommand(query.ToString(), connection);
                    var animals = new List<Animal>();

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            animals.Add(new Animal
                            {
                                ChipId = reader.GetInt32(reader.GetOrdinal("chip_id")),
                                AnimalType = reader.GetString(reader.GetOrdinal("animal_type")),
                                Age = reader.GetInt32(reader.GetOrdinal("age")),
                                Gender = reader.GetString(reader.GetOrdinal("gender")),
                                Breed = reader.GetString(reader.GetOrdinal("breed")),
                                Color = reader.GetString(reader.GetOrdinal("color")),
                                HealthStatus = reader.GetString(reader.GetOrdinal("health_status")),
                                DateChipped = reader.GetDateTime(reader.GetOrdinal("date_chipped")),
                                Notes = reader.IsDBNull(reader.GetOrdinal("notes")) ? null : reader.GetString(reader.GetOrdinal("notes")),
                                IsTreated = CheckIfTreated(reader.GetInt32(reader.GetOrdinal("chip_id")))
                            });
                        }
                    }

                    AnimalsDataGrid.ItemsSource = animals;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки данных о животных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Проверка наличия записи в таблице diagnosis_and_treatment
        private bool CheckIfTreated(int chipId)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                try
                {
                    connection.Open();
                    var query = "SELECT COUNT(*) FROM diagnosis_and_treatment WHERE animal_id = @ChipId";
                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ChipId", chipId);
                        int count = Convert.ToInt32(command.ExecuteScalar());
                        return count > 0;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка проверки статуса лечения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
            }
        }
        // Добавление нового животного
        private void AddAnimal_Click(object sender, RoutedEventArgs e)
        {
            var addAnimalWindow = new AddEditAnimalWindow(_connectionString);
            if (addAnimalWindow.ShowDialog() == true)
            {
                LoadAnimals();
            }
        }

        // Удаление выбранного животного
        private void DeleteAnimal_Click(object sender, RoutedEventArgs e)
        {
            if (AnimalsDataGrid.SelectedItem is Animal selectedAnimal)
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    try
                    {
                        connection.Open();
                        var query = "DELETE FROM animals WHERE chip_id = @ChipId";
                        using (var command = new NpgsqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@ChipId", selectedAnimal.ChipId);
                            command.ExecuteNonQuery();
                        }
                        MessageBox.Show("Животное удалено.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadAnimals();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите животное для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Диагностика и лечение заболеваний
        private void DiagnosisAndTreatment_Click(object sender, RoutedEventArgs e)
        {
            if (AnimalsDataGrid.SelectedItem is Animal selectedAnimal)
            {
                var diagnosisWindow = new DiagnosisAndTreatmentWindow(selectedAnimal);
                if (diagnosisWindow.ShowDialog() == true)
                {
                    LoadAnimals();
                }
            }
            else
            {
                MessageBox.Show("Выберите животное для диагностики и лечения.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Проведение осмотра
        private void ConductExamination_Click(object sender, RoutedEventArgs e)
        {
            if (AnimalsDataGrid.SelectedItem is Animal selectedAnimal)
            {
                var examinationWindow = new ExaminationWindow(selectedAnimal);
                if (examinationWindow.ShowDialog() == true)
                {
                    LoadAnimals();
                }
            }
            else
            {
                MessageBox.Show("Выберите животное для проведения осмотра.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Возврат в предыдущее окно
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var previousWindow = new MainWindow();
            this.Close();
        }
    }
}