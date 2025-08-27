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

namespace Kursferm.Бухгалтер
{
    public partial class AnimalWindow : Window
    {
        private readonly string _connectionString = "Host=localhost;Port=5432;Username=postgres;Password=123;Database=Farm";

        public AnimalWindow()
        {
            InitializeComponent();
            LoadAnimalTypes();
            LoadAnimals();
        }

        private void LoadAnimalTypes()
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                connection.Open();
                var command = new NpgsqlCommand("SELECT DISTINCT animal_type FROM animals", connection);
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        AnimalTypeComboBox.Items.Add(reader["animal_type"].ToString());
                    }
                }
            }
        }

        private void LoadAnimals(string filterQuery = "")
        {
            using (var connection = new NpgsqlConnection(_connectionString))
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
                            Notes = reader.IsDBNull(reader.GetOrdinal("notes")) ? null : reader.GetString(reader.GetOrdinal("notes"))
                        });
                    }
                }

                AnimalsDataGrid.ItemsSource = animals;
            }
        }

        private void ApplyFilter_Click(object sender, RoutedEventArgs e)
        {
            var filters = new List<string>();

            if (!string.IsNullOrEmpty(AnimalTypeComboBox.Text))
                filters.Add($"animal_type = '{AnimalTypeComboBox.Text}'");

            if (GenderComboBox.SelectedItem is ComboBoxItem selectedGenderItem)
            {
                var gender = selectedGenderItem.Tag?.ToString();
                if (!string.IsNullOrEmpty(gender))
                    filters.Add($"gender = '{gender}'");
            }

            if (!string.IsNullOrEmpty(AgeTextBox.Text))
                filters.Add($"age = {AgeTextBox.Text}");

            if (!string.IsNullOrEmpty(ColorTextBox.Text))
                filters.Add($"color ILIKE '%{ColorTextBox.Text}%'");

            var filterQuery = string.Join(" AND ", filters);
            LoadAnimals(filterQuery);
        }

        

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            
            this.Close();
        }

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
        

        private void ToggleFilterPanel_Click(object sender, RoutedEventArgs e)
        {
            FilterPanel.Visibility = FilterPanel.Visibility == Visibility.Visible
                ? Visibility.Collapsed
                : Visibility.Visible;
        }

        private void ResetFilter_Click(object sender, RoutedEventArgs e)
        {
            AnimalTypeComboBox.SelectedIndex = -1;
            GenderComboBox.SelectedIndex = -1;
            AgeTextBox.Clear();
            ColorTextBox.Clear();

            LoadAnimals();
        }
    }
}
