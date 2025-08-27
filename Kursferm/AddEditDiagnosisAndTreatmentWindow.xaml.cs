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
    public partial class AddEditDiagnosisAndTreatmentWindow : Window
    {
        private readonly string _connectionString = "Server=localhost;Port=5432;Username=postgres;Password=123;Database=Farm";
        private int? _id;
        private int _chipId;

        public AddEditDiagnosisAndTreatmentWindow(int? id = null, int chipId = 0)
        {
            InitializeComponent();
            _id = id;
            _chipId = chipId;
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
                    var query = "SELECT * FROM diagnosis_and_treatment WHERE id = @Id";
                    var command = new NpgsqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Id", _id.Value);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            ChipIdTextBox.Text = reader["chip_id"].ToString();
                            DiagnosisDateDatePicker.SelectedDate = reader.GetDateTime(reader.GetOrdinal("diagnosis_date"));
                            DiagnosisTextBox.Text = reader["diagnosis"].ToString();
                            TreatmentTextBox.Text = reader["treatment"].ToString();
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
                    var query = _id.HasValue ? "UPDATE diagnosis_and_treatment SET chip_id = @ChipId, diagnosis_date = @DiagnosisDate, diagnosis = @Diagnosis, treatment = @Treatment, notes = @Notes WHERE id = @Id" : "INSERT INTO diagnosis_and_treatment (chip_id, diagnosis_date, diagnosis, treatment, notes) VALUES (@ChipId, @DiagnosisDate, @Diagnosis, @Treatment, @Notes)";
                    var command = new NpgsqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ChipId", _chipId);
                    command.Parameters.AddWithValue("@DiagnosisDate", DiagnosisDateDatePicker.SelectedDate);
                    command.Parameters.AddWithValue("@Diagnosis", DiagnosisTextBox.Text);
                    command.Parameters.AddWithValue("@Treatment", TreatmentTextBox.Text);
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