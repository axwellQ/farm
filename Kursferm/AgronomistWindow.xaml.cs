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
    public partial class AgronomistWindow : Window
    {
        private readonly string _connectionString = "Server=localhost;Port=5432;Username=postgres;Password=123;Database=Farm";

        public AgronomistWindow()
        {
            InitializeComponent();
            LoadCrops();
        }

        // Загрузка данных о культурах
        private void LoadCrops()
        {
            using (var connection = new NpgsqlConnection(_connectionString))
            {
                try
                {
                    connection.Open();
                    var query = @" SELECT 
                            id AS ""ID"", 
                            name AS ""Название"", 
                            area AS ""Площадь (га)"", 
                            yield AS ""Урожайность (ц/га)"", 
                            planting_date AS ""Дата посадки"", 
                            harvest_date AS ""Дата сбора"", 
                            growth_stage AS ""Стадия роста"", 
                            notes AS ""Примечания"",
                            seeds_or_fertilizers as ""Удобрение или семена""
                        FROM crops";
                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        var adapter = new NpgsqlDataAdapter(command);
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        if (dataTable.Rows.Count == 0)
                        {
                            MessageBox.Show("В таблице нет данных.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                        }

                        CropsDataGrid.ItemsSource = dataTable.DefaultView;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки культур: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        // Добавление новой культуры
        private void AddCrop_Click(object sender, RoutedEventArgs e)
        {
            var addEditWindow = new AddEditCropWindow();
            if (addEditWindow.ShowDialog() == true)
            {
                LoadCrops();
            }
        }

        // Редактирование выбранной культуры
        private void EditCrop_Click(object sender, RoutedEventArgs e)
        {
            if (CropsDataGrid.SelectedItem is DataRowView selectedRow)
            {
                int cropId = Convert.ToInt32(selectedRow["ID"]);
                var addEditWindow = new AddEditCropWindow(cropId);
                if (addEditWindow.ShowDialog() == true)
                {
                    LoadCrops();
                }
            }
            else
            {
                MessageBox.Show("Выберите культуру для редактирования.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Удаление выбранной культуры
        private void DeleteCrop_Click(object sender, RoutedEventArgs e)
        {
            if (CropsDataGrid.SelectedItem is DataRowView selectedRow)
            {
                int cropId = Convert.ToInt32(selectedRow["ID"]);
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    try
                    {
                        connection.Open();
                        var query = "DELETE FROM crops WHERE id = @Id";
                        using (var command = new NpgsqlCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@Id", cropId);
                            command.ExecuteNonQuery();
                        }
                        MessageBox.Show("Культура удалена.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                        LoadCrops();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }

        // Выбор семян и удобрений
        private void SelectSeedsAndFertilizers_Click(object sender, RoutedEventArgs e)
        {
            if (CropsDataGrid.SelectedItem is DataRowView selectedRow)
            {
                int cropId = Convert.ToInt32(selectedRow["ID"]);
                var selectSeedsOrFertilizersWindow = new SelectSeedsOrFertilizersWindow(cropId);
                if (selectSeedsOrFertilizersWindow.ShowDialog() == true)
                {
                    LoadCrops();
                }
            }
            else
            {
                MessageBox.Show("Выберите культуру для выбора семян и удобрений.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Контроль за ростом и развитием
        private void MonitorGrowthAndDevelopment_Click(object sender, RoutedEventArgs e)
        {
            if (CropsDataGrid.SelectedItem is DataRowView selectedRow)
            {
                int cropId = Convert.ToInt32(selectedRow["ID"]);
                var monitorGrowthAndDevelopmentWindow = new MonitorGrowthAndDevelopmentWindow(cropId);
                if (monitorGrowthAndDevelopmentWindow.ShowDialog() == true)
                {
                    LoadCrops();
                }
            }
            else
            {
                MessageBox.Show("Выберите культуру для контроля за ростом и развитием.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Возврат в предыдущее окно
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            this.Close();
        }
    }
}