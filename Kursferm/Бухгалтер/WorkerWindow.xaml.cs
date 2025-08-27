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

namespace Kursferm.Бухгалтер
{
    /// <summary>
    /// Логика взаимодействия для WorkerWindow.xaml
    /// </summary>
   
        public partial class WorkerWindow : Window
        {
            private readonly string _connectionString = "Host=localhost;Port=5432;Username=postgres;Password=123;Database=Farm";

            public WorkerWindow()
            {
                InitializeComponent();
                this.Loaded += WorkersWindow_Loaded; // Привязка обработчика загрузки
            }

            private void WorkersWindow_Loaded(object sender, RoutedEventArgs e)
            {
                Console.WriteLine("WorkersWindow Loaded event triggered.");
                LoadWorkers(); // Загрузка данных при первом отображении окна
            }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
        
            this.Close();  // Закрывает текущее окно
        }
        private void LoadWorkers()
            {
                try
                {
                    Console.WriteLine("Loading workers...");
                    using (var connection = new NpgsqlConnection(_connectionString))
                    {
                        connection.Open();
                        Console.WriteLine("Database connection opened.");

                        string query = "SELECT * FROM Workers";
                        var adapter = new NpgsqlDataAdapter(query, connection);
                        var dataTable = new DataTable();
                        adapter.Fill(dataTable);

                        if (dataTable.Rows.Count > 0)
                        {
                            Console.WriteLine($"Rows fetched: {dataTable.Rows.Count}");
                            WorkerDataGrid.ItemsSource = dataTable.DefaultView; // Привязка данных
                        }
                        else
                        {
                            Console.WriteLine("No data found in Workers table.");
                            WorkerDataGrid.ItemsSource = null;
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при загрузке данных: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    Console.WriteLine($"Exception: {ex.Message}");
                }
            }
        } }