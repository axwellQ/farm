using Npgsql;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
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
using ClosedXML.Excel;
using Xceed.Words.NET;
using System.IO;
using Xceed.Document.NET;
using Kursferm.Бухгалтер;

namespace Kursferm
{
    public partial class AccountantWindow : Window
    {
        public AccountantWindow()
        {
            InitializeComponent();
        }

        private void OpenAnimals_Click(object sender, RoutedEventArgs e)
        {
            var animalWindow = new AnimalWindow();
            animalWindow.Show();
        }
        private void OpenWorkers_Click(object sender, RoutedEventArgs e)
        {
            var workersWindow = new WorkerWindow();
            workersWindow.Show();
        }

        private void OpenClientsSuppliers_Click(object sender, RoutedEventArgs e)
        {
            var clientsSuppliersWindow = new ClientSupplierWindow();
            clientsSuppliersWindow.Show();
        }
 
        private void OpenCrops_Click(object sender, RoutedEventArgs e)
        {
            var cropsWindow = new CropWindow();
            cropsWindow.Show();
        }

        private void OpenOrders_Click(object sender, RoutedEventArgs e)
        {
            var ordersWindow = new OrderWindow();
            ordersWindow.Show();
        }
        private void OpenReports_Click(object sender, RoutedEventArgs e)
        {
            var reportsWindow = new ReportWindow();
            reportsWindow.Show();
        }
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            // Пример перехода на другое окно
            var previousWindow = new MainWindow(); // Замените "PreviousWindow" на имя вашего окна
            previousWindow.Show();  // Открывает новое окно
            this.Close();  // Закрывает текущее окно
        }
    }
}