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

using System.Windows;

namespace Kursferm
{
    public partial class DashboardWindow : Window
    {
        public DashboardWindow()
        {
            InitializeComponent();
        }


        private void OpenWorkers_Click(object sender, RoutedEventArgs e)
        {
            var workersWindow = new WorkersWindow();
            workersWindow.Show();
        }

        private void OpenClientsSuppliers_Click(object sender, RoutedEventArgs e)
        {
            var clientsSuppliersWindow = new ClientsSuppliersWindow();
            clientsSuppliersWindow.Show();
        }

        private void OpenAnimals_Click(object sender, RoutedEventArgs e)
        {
            var animalsWindow = new AnimalsWindow();
            animalsWindow.Show();
        }

        private void OpenCrops_Click(object sender, RoutedEventArgs e)
        {
            var cropsWindow = new CropsWindow();
            cropsWindow.Show();
        }

        private void OpenOrders_Click(object sender, RoutedEventArgs e)
        {
            var ordersWindow = new OrdersWindow();
            ordersWindow.Show();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            var previousWindow = new MainWindow();
            previousWindow.Show();
            this.Close();  
        }
    }
}
