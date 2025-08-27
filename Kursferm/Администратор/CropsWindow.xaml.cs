using DocumentFormat.OpenXml.Office2010.Excel;
using DocumentFormat.OpenXml.Wordprocessing;
using Npgsql;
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
using Xceed.Pdf;


namespace Kursferm
{
    /// <summary>
    /// Логика взаимодействия для CropsWindow.xaml
    /// </summary>
    public partial class CropsWindow : Window
    {
        private readonly string _connectionString;

        public CropsWindow()
        {
            InitializeComponent();
            _connectionString = "Server=localhost;Port=5432;Username=postgres;Password=123;Database=Farm";
            LoadCrops();
        }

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
                            notes AS ""Примечания""
                        FROM crops";
                    using (var command = new NpgsqlCommand(query, connection))
                    {
                        var adapter = new NpgsqlDataAdapter(command);
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        CropsDataGrid.ItemsSource = dataTable.DefaultView;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки культур: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void AddCrop_Click(object sender, RoutedEventArgs e)
        {
            var addEditWindow = new AddEditCropWindow();
            if (addEditWindow.ShowDialog() == true)
            {
                LoadCrops();
            }
        }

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
        }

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

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var previousWindow = new DashboardWindow();
            this.Close();
        }
    }
}
