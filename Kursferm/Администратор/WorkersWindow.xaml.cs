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

namespace Kursferm
{
    public partial class WorkersWindow : Window
    {
        private readonly string _connectionString = "Host=localhost;Port=5432;Username=postgres;Password=123;Database=Farm";

        public WorkersWindow()
        {
            InitializeComponent();
            this.Loaded += WorkersWindow_Loaded; // Привязка обработчика загрузки
        }

        private void WorkersWindow_Loaded(object sender, RoutedEventArgs e)
        {
            Console.WriteLine("WorkersWindow Loaded event triggered.");
            LoadWorkers(); // Загрузка данных при первом отображении окна
        }

        private void LoadWorkers()
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();

                    string query = "SELECT * FROM Workers";
                    var adapter = new NpgsqlDataAdapter(query, connection);
                    var dataTable = new DataTable();
                    adapter.Fill(dataTable);

                    if (dataTable.Rows.Count > 0)
                    {
                        WorkersDataGrid.ItemsSource = dataTable.DefaultView;

                        // Переименование столбцов
                        WorkersDataGrid.Columns[0].Header = "Идентификатор";
                        WorkersDataGrid.Columns[1].Header = "Имя";
                        WorkersDataGrid.Columns[2].Header = "Должность";
                        WorkersDataGrid.Columns[3].Header = "Возраст";
                        WorkersDataGrid.Columns[4].Header = "Зарплата";
                        WorkersDataGrid.Columns[5].Header = "Описание задачи";
                        WorkersDataGrid.Columns[6].Header = "Дата выполнения";
                        WorkersDataGrid.Columns[7].Header = "Объем работы";
                    }
                    else
                    {
                        WorkersDataGrid.ItemsSource = null;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            // Пример перехода на другое окно
            var previousWindow = new DashboardWindow(); // Замените "PreviousWindow" на имя вашего окна
            
            this.Close();  // Закрывает текущее окно
        }
        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            Console.WriteLine("Add button clicked.");
            var addWindow = new AddEditWorkerWindow();
            if (addWindow.ShowDialog() == true)
            {
                LoadWorkers();
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            if (WorkersDataGrid.SelectedItem is DataRowView selectedRow)
            {
                int workerId = Convert.ToInt32(selectedRow["Id"]);
                Console.WriteLine($"Edit button clicked for worker Id: {workerId}");

                var editWindow = new AddEditWorkerWindow(workerId); // Передаем ID сотрудника
                if (editWindow.ShowDialog() == true)
                {
                    LoadWorkers();
                }
            }
            else
            {
                MessageBox.Show("Выберите сотрудника для редактирования", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (WorkersDataGrid.SelectedItem is DataRowView selectedRow)
            {
                try
                {
                    int workerId = Convert.ToInt32(selectedRow["Id"]);
                    Console.WriteLine($"Delete button clicked for worker Id: {workerId}");

                    using (var connection = new NpgsqlConnection(_connectionString))
                    {
                        connection.Open();
                        string query = "DELETE FROM Workers WHERE Id = @Id";
                        var command = new NpgsqlCommand(query, connection);
                        command.Parameters.AddWithValue("@Id", workerId);
                        command.ExecuteNonQuery();
                    }

                    LoadWorkers();
                    MessageBox.Show("Сотрудник успешно удален", "Удаление", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    Console.WriteLine($"Exception: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("Выберите сотрудника для удаления", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
    }
}