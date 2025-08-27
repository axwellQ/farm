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
    public partial class AddEditWorkerWindow : Window
    {
        private readonly string _connectionString = "Host=localhost;Port=5432;Username=postgres;Password=123;Database=Farm";
        private readonly int? _workerId;

        public WorkerModel CurrentWorker { get; set; }

        public AddEditWorkerWindow(int? workerId = null)
        {
            InitializeComponent();
            _workerId = workerId;
            if (_workerId.HasValue)
            {
                LoadWorkerData();
            }
        }

        private void LoadWorkerData()
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Workers WHERE Id = @Id";
                    var command = new NpgsqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Id", _workerId.Value);
                    var reader = command.ExecuteReader();
                    if (reader.Read())
                    {
                        NameTextBox.Text = reader["Name"].ToString();
                        PositionTextBox.Text = reader["Position"].ToString();
                        AgeTextBox.Text = reader["Age"].ToString();
                        SalaryTextBox.Text = reader["Salary"].ToString();
                        TaskDescriptionTextBox.Text = reader["TaskDescription"].ToString();
                        TaskDatePicker.SelectedDate = Convert.ToDateTime(reader["TaskDate"]);
                        WorkAmountTextBox.Text = reader["WorkAmount"].ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using (var connection = new NpgsqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = _workerId.HasValue
                        ? "UPDATE Workers SET Name = @Name, Position = @Position, Age = @Age, Salary = @Salary, TaskDescription = @TaskDescription, TaskDate = @TaskDate, WorkAmount = @WorkAmount WHERE Id = @Id"
                        : "INSERT INTO Workers (Name, Position, Age, Salary, TaskDescription, TaskDate, WorkAmount) VALUES (@Name, @Position, @Age, @Salary, @TaskDescription, @TaskDate, @WorkAmount)";

                    var command = new NpgsqlCommand(query, connection);
                    if (_workerId.HasValue)
                        command.Parameters.AddWithValue("@Id", _workerId.Value);

                    command.Parameters.AddWithValue("@Name", NameTextBox.Text);
                    command.Parameters.AddWithValue("@Position", PositionTextBox.Text);
                    command.Parameters.AddWithValue("@Age", int.Parse(AgeTextBox.Text));
                    command.Parameters.AddWithValue("@Salary", decimal.Parse(SalaryTextBox.Text));
                    command.Parameters.AddWithValue("@TaskDescription", TaskDescriptionTextBox.Text);
                    command.Parameters.AddWithValue("@TaskDate", TaskDatePicker.SelectedDate);
                    command.Parameters.AddWithValue("@WorkAmount", int.Parse(WorkAmountTextBox.Text));

                    command.ExecuteNonQuery();
                    MessageBox.Show("Данные сохранены", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    DialogResult = true;
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void Close(object sender, RoutedEventArgs e)
        {
            this.Close();

        }
    }

    public class WorkerModel
    {
        public string Name { get; set; }
        public string Position { get; set; }
        public int Age { get; set; }
        public decimal Salary { get; set; }
        public string TaskDescription { get; set; }
        public DateTime TaskDate { get; set; }
        public int WorkAmount { get; set; }
    }
}