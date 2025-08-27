using Npgsql;
using System;
using System.Windows;

namespace Kursferm
{
    public partial class DiagnosisAndTreatmentWindow : Window
    {
        private readonly string _connectionString = "Server=localhost;Port=5432;Username=postgres;Password=123;Database=Farm";
        private int _animalId;

        public DiagnosisAndTreatmentWindow(Animal animal)
        {
            InitializeComponent();
            _animalId = animal.ChipId;
        }

        // Сохранение данных
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                try
                {
                    connection.Open();
                    var query = "INSERT INTO diagnosis_and_treatment (animal_id, diagnosis, treatment, notes) VALUES (@AnimalId, @Diagnosis, @Treatment, @Notes)";
                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@AnimalId", _animalId);
                        command.Parameters.AddWithValue("@Diagnosis", DiagnosisTextBox.Text);
                        command.Parameters.AddWithValue("@Treatment", TreatmentTextBox.Text);
                        command.Parameters.AddWithValue("@Notes", NotesTextBox.Text);
                        command.ExecuteNonQuery();
                    }
                    MessageBox.Show("Данные сохранены.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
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