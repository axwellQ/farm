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
    public partial class AddEditCropWindow : Window
    {
        private readonly string _connectionString;
        private readonly int? _cropId;

        public AddEditCropWindow(int? cropId = null)
        {
            InitializeComponent();
            _connectionString = "Server=localhost;Port=5432;Username=postgres;Password=123;Database=Farm";
            _cropId = cropId;

            if (_cropId.HasValue)
            {
                LoadCropDetails();
            }
        }

        private void LoadCropDetails()
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                try
                {
                    connection.Open();
                    var query = "SELECT * FROM crops WHERE id = @Id";
                    var command = new NpgsqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Id", _cropId.Value);
                    var reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        CropNameTextBox.Text = reader["name"].ToString();
                        AreaTextBox.Text = reader["area"].ToString();
                        YieldTextBox.Text = reader["yield"].ToString();
                        PlantingDatePicker.SelectedDate = reader["planting_date"] as DateTime?;
                        HarvestDatePicker.SelectedDate = reader["harvest_date"] as DateTime?;
                        GrowthStageTextBox.Text = reader["growth_stage"].ToString();
                        NotesTextBox.Text = reader["notes"].ToString();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки данных культуры: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void SaveCropButton_Click(object sender, RoutedEventArgs e)
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                try
                {
                    connection.Open();
                    NpgsqlCommand command;

                    if (_cropId.HasValue) // Редактирование
                    {
                        command = new NpgsqlCommand(@"
                            UPDATE crops 
                            SET name = @Name, 
                                area = @Area, 
                                yield = @Yield, 
                                planting_date = @PlantingDate, 
                                harvest_date = @HarvestDate, 
                                growth_stage = @GrowthStage, 
                                notes = @Notes 
                            WHERE id = @Id", connection);
                        command.Parameters.AddWithValue("@Id", _cropId.Value);
                    }
                    else // Добавление
                    {
                        command = new NpgsqlCommand(@"
                            INSERT INTO crops (name, area, yield, planting_date, harvest_date, growth_stage, notes) 
                            VALUES (@Name, @Area, @Yield, @PlantingDate, @HarvestDate, @GrowthStage, @Notes)", connection);
                    }

                    command.Parameters.AddWithValue("@Name", CropNameTextBox.Text);
                    command.Parameters.AddWithValue("@Area", decimal.Parse(AreaTextBox.Text));
                    command.Parameters.AddWithValue("@Yield", decimal.Parse(YieldTextBox.Text));
                    command.Parameters.AddWithValue("@PlantingDate", PlantingDatePicker.SelectedDate ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@HarvestDate", HarvestDatePicker.SelectedDate ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@GrowthStage", GrowthStageTextBox.Text);
                    command.Parameters.AddWithValue("@Notes", NotesTextBox.Text);

                    command.ExecuteNonQuery();
                    MessageBox.Show("Данные сохранены.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка сохранения данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void Close(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}