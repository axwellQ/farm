using System;
using System.Data;
using System.Windows;
using Npgsql;

namespace Kursferm
{
    public partial class SelectSeedsOrFertilizersWindow : Window
    {
        private readonly string _connectionString = "Server=localhost;Port=5432;Username=postgres;Password=123;Database=Farm";
        private int _cropId;

        public SelectSeedsOrFertilizersWindow(int cropId)
        {
            InitializeComponent();
            _cropId = cropId;
            LoadSeedsAndFertilizers();
        }

        // Загрузка данных о семенах и удобрениях
        private void LoadSeedsAndFertilizers()
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                try
                {
                    connection.Open();
                    var query = @"SELECT 
                            id AS ""ID"", 
                            name AS ""Название"", 
                            type AS ""Тип"", 
                            quantity AS ""Количество"", 
                            delivery_date AS ""Дата поставки"", 
                            notes AS ""Примечания""
                        FROM seeds_and_fertilizers";
                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        var adapter = new NpgsqlDataAdapter(command);
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        SeedsOrFertilizersDataGrid.ItemsSource = dataTable.DefaultView;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки семян и удобрений: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Сохранение выбранного семени или удобрения
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (SeedsOrFertilizersDataGrid.SelectedItem is DataRowView selectedRow)
            {
                int selectedId = Convert.ToInt32(selectedRow["ID"]);
                string selectedName = selectedRow["Название"].ToString();

                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    try
                    {
                        connection.Open();
                        var query = "UPDATE crops SET seeds_or_fertilizers = @SelectedName WHERE id = @CropId";
                        using (var command = new NpgsqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@SelectedName", selectedName);
                            command.Parameters.AddWithValue("@CropId", _cropId);
                            command.ExecuteNonQuery();
                        }
                        MessageBox.Show("Семена или удобрения сохранены.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        this.DialogResult = true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите семена или удобрения.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Отмена
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}