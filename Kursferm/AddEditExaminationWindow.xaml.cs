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
    public partial class AddEditExaminationWindow : Window
    {
        private readonly string _connectionString = "Server=localhost;Port=5432;Username=postgres;Password=123;Database=Farm";
        private int? _id;
        private int _chipId;

        public AddEditExaminationWindow(int? id = null, int chipId = 0)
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
                    var query = "SELECT * FROM examinations WHERE id = @Id";
                    var command = new NpgsqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Id", _id.Value);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            ChipIdTextBox.Text = reader["chip_id"].ToString();
                            ExaminationDateDatePicker.SelectedDate = reader.GetDateTime(reader.GetOrdinal("examination_date"));
                            ResultTextBox.Text = reader["result"].ToString();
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
                    var query = _id.HasValue ? "UPDATE examinations SET chip_id = @ChipId, examination_date = @ExaminationDate, result = @Result, notes = @Notes WHERE id = @Id" : "INSERT INTO examinations (chip_id, examination_date, result, notes) VALUES (@ChipId, @ExaminationDate, @Result, @Notes)";
                    var command = new NpgsqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ChipId", _chipId);
                    command.Parameters.AddWithValue("@ExaminationDate", ExaminationDateDatePicker.SelectedDate);
                    command.Parameters.AddWithValue("@Result", ResultTextBox.Text);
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