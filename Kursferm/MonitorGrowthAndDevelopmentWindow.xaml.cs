using System;
using System.Data;
using System.Windows;
using Npgsql;

namespace Kursferm
{
    public partial class MonitorGrowthAndDevelopmentWindow : Window
    {
        private readonly string _connectionString = "Server=localhost;Port=5432;Username=postgres;Password=123;Database=Farm";
        private int _cropId;

        public MonitorGrowthAndDevelopmentWindow(int cropId)
        {
            InitializeComponent();
            _cropId = cropId;
            LoadGrowthAndDevelopment();
        }

        // Загрузка данных о контроле за ростом и развитием
        private void LoadGrowthAndDevelopment()
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                try
                {
                    connection.Open();
                    var query = @"
                SELECT 
                    gd.id AS ""ID"", 
                    c.name AS ""Название культуры"", 
                    gd.growth_stage AS ""Стадия роста"", 
                    gd.check_date AS ""Дата проверки"", 
                    gd.notes AS ""Примечания""
                FROM growth_and_development gd
                JOIN crops c ON gd.crop_id = c.id
                WHERE gd.crop_id = @CropId";
                    var command = new NpgsqlCommand(query, connection);
                    command.Parameters.AddWithValue("@CropId", _cropId);
                    var adapter = new NpgsqlDataAdapter(command);
                    var dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    if (dataTable.Rows.Count == 0)
                    {
                        MessageBox.Show("В таблице нет данных.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    }

                    GrowthAndDevelopmentDataGrid.ItemsSource = dataTable.DefaultView;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки данных о контроле за ростом и развитием: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Добавление новой записи
        private void AddRecord_Click(object sender, RoutedEventArgs e)
        {
            var addEditWindow = new AddEditGrowthAndDevelopmentWindow(_cropId);
            if (addEditWindow.ShowDialog() == true)
            {
                LoadGrowthAndDevelopment();
            }
        }

        // Редактирование выбранной записи
        private void EditSelected_Click(object sender, RoutedEventArgs e)
        {
            if (GrowthAndDevelopmentDataGrid.SelectedItem is DataRowView selectedRow)
            {
                int id = Convert.ToInt32(selectedRow["ID"]);
                var addEditWindow = new AddEditGrowthAndDevelopmentWindow(id, _cropId);
                if (addEditWindow.ShowDialog() == true)
                {
                    LoadGrowthAndDevelopment();
                }
            }
            else
            {
                MessageBox.Show("Выберите запись для редактирования.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Удаление выбранной записи
        private void DeleteSelected_Click(object sender, RoutedEventArgs e)
        {
            if (GrowthAndDevelopmentDataGrid.SelectedItem is DataRowView selectedRow)
            {
                int id = Convert.ToInt32(selectedRow["ID"]);
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    try
                    {
                        connection.Open();
                        var query = "DELETE FROM growth_and_development WHERE id = @Id";
                        using (var command = new NpgsqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@Id", id);
                            command.ExecuteNonQuery();
                        }
                        MessageBox.Show("Запись удалена.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadGrowthAndDevelopment();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        // Возврат в предыдущее окно
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var previousWindow = new AgronomistWindow();
            this.Close();
        }
    }
}