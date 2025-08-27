using System;
using System.Data;
using Npgsql;
using System.Windows;
using System.Windows.Controls;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Axes;
using Excel = Microsoft.Office.Interop.Excel;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Office2010.Excel;

namespace Kursferm.Бухгалтер
{
    public partial class ReportWindow : Window
    {
        private string connectionString = "Host=localhost;Port=5432;Username=postgres;Password=123;Database=Farm";
        private DataTable yieldChartData = new DataTable();

        public ReportWindow()
        {
            InitializeComponent();
        }

        private void GenerateReport_Click(object sender, RoutedEventArgs e)
        {
            string selectedReport = ((ComboBoxItem)ReportTypeComboBox.SelectedItem)?.Content.ToString();
            if (string.IsNullOrEmpty(selectedReport))
            {
                MessageBox.Show("Выберите тип отчета.");
                return;
            }

            if (selectedReport == "График урожайности")
            {
                if (StartDatePicker.SelectedDate == null || EndDatePicker.SelectedDate == null)
                {
                    MessageBox.Show("Укажите начальную и конечную даты для графика урожайности.");
                    return;
                }
            }

            YieldChart.Visibility = Visibility.Collapsed;
            ReportDataGrid.Visibility = Visibility.Collapsed;

            switch (selectedReport)
            {
                case "Отчёт по животным":
                    LoadAnimalReport();
                    ReportDataGrid.Visibility = Visibility.Visible;
                    break;
                case "Отчёт по культурам":
                    LoadCropReport();
                    ReportDataGrid.Visibility = Visibility.Visible;
                    break;
                case "График урожайности":
                    GenerateYieldChart();
                    YieldChart.Visibility = Visibility.Visible;
                    break;
                default:
                    MessageBox.Show("Неизвестный тип отчета.");
                    break;
            }
        }

        private void ExportToExcel_Click(object sender, RoutedEventArgs e)
        {
            DataTable dataTableToExport = null;

            if (ReportDataGrid.Visibility == Visibility.Visible && ReportDataGrid.ItemsSource is DataView dataView)
            {
                dataTableToExport = dataView.ToTable();
            }
            else if (YieldChart.Visibility == Visibility.Visible && yieldChartData.Rows.Count > 0)
            {
                dataTableToExport = yieldChartData;
            }

            if (dataTableToExport == null || dataTableToExport.Rows.Count == 0)
            {
                MessageBox.Show("Нет данных для экспорта.");
                return;
            }

            Microsoft.Win32.SaveFileDialog saveFileDialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "Excel Files|*.xlsx",
                Title = "Сохранить отчет",
                FileName = "Отчет.xlsx"
            };

            if (saveFileDialog.ShowDialog() != true) return;

            string filePath = saveFileDialog.FileName;

            try
            {
                Excel.Application excelApp = new Excel.Application();
                Excel.Workbook workbook = excelApp.Workbooks.Add(Type.Missing);
                Excel.Worksheet worksheet = (Excel.Worksheet)workbook.Sheets[1];
                worksheet.Name = "Отчет";

                // Заголовки
                for (int i = 0; i < dataTableToExport.Columns.Count; i++)
                    worksheet.Cells[1, i + 1] = dataTableToExport.Columns[i].ColumnName;

                // Данные
                for (int r = 0; r < dataTableToExport.Rows.Count; r++)
                    for (int c = 0; c < dataTableToExport.Columns.Count; c++)
                        worksheet.Cells[r + 2, c + 1] = dataTableToExport.Rows[r][c]?.ToString();

                worksheet.Columns.AutoFit();

                if (dataTableToExport == yieldChartData)
                {
                    // Диапазоны данных
                    Excel.Range categoryRange = worksheet.Range[
                        worksheet.Cells[2, 1],
                        worksheet.Cells[dataTableToExport.Rows.Count + 1, 1]
                    ];
                    Excel.Range valueRange = worksheet.Range[
                        worksheet.Cells[2, 2],
                        worksheet.Cells[dataTableToExport.Rows.Count + 1, 2]
                    ];

                    // Создание диаграммы
                    Excel.ChartObjects chartObjects = (Excel.ChartObjects)worksheet.ChartObjects();
                    Excel.ChartObject chartObject = chartObjects.Add(300, 50, 600, 400);
                    Excel.Chart chart = chartObject.Chart;

                    // Тип диаграммы: горизонтальная линейчатая
                    chart.ChartType = Excel.XlChartType.xlBarClustered;

                    // Добавление данных
                    Excel.Series series = chart.SeriesCollection().NewSeries();
                    series.Values = valueRange;
                    series.XValues = categoryRange;
                    series.Name = "Урожайность";

                    // Настройка осей и заголовка
                    chart.HasTitle = true;
                    chart.ChartTitle.Text = "График урожайности";

                    Excel.Axis valueAxis = (Excel.Axis)chart.Axes(Excel.XlAxisType.xlValue);
                    valueAxis.HasTitle = true;
                    valueAxis.AxisTitle.Text = "Урожайность (кг/га)";

                    Excel.Axis categoryAxis = (Excel.Axis)chart.Axes(Excel.XlAxisType.xlCategory);
                    categoryAxis.HasTitle = true;
                    categoryAxis.AxisTitle.Text = "Культура";

                    // Инвертировать порядок категорий (как на изображении)
                    categoryAxis.ReversePlotOrder = true;
                }

                workbook.SaveAs(filePath);
                excelApp.Visible = true;

                MessageBox.Show("Файл успешно сохранён! В Excel добавлен график.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при экспорте: {ex.Message}");
            }
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void GenerateYieldChart()
        {
            var chartValues = new List<BarItem>();
            var labels = new List<string>();

            yieldChartData.Clear();
            yieldChartData.Columns.Clear();
            yieldChartData.Rows.Clear();

            yieldChartData.Columns.Add("Культура", typeof(string));
            yieldChartData.Columns.Add("Урожайность (кг/га)", typeof(double));

            DateTime startDate = StartDatePicker.SelectedDate.Value.Date;
            DateTime endDate = EndDatePicker.SelectedDate.Value.Date;

            using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = @"SELECT name, yield FROM crops WHERE planting_date >= @startDate AND planting_date <= @endDate";

                    NpgsqlCommand command = new NpgsqlCommand(query, connection);
                    command.Parameters.AddWithValue("startDate", startDate);
                    command.Parameters.AddWithValue("endDate", endDate);

                    NpgsqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        if (reader["yield"] != DBNull.Value && double.TryParse(reader["yield"].ToString(), out double yieldValue))
                        {
                            string cropName = reader["name"].ToString();
                            labels.Add(cropName);
                            chartValues.Add(new BarItem { Value = yieldValue });
                            yieldChartData.Rows.Add(cropName, yieldValue);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
                    return;
                }
            }

            var plotModel = new PlotModel { Title = $"График урожайности с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}" };

            var barSeries = new BarSeries
            {
                Title = "Урожайность",
                ItemsSource = chartValues,
                LabelPlacement = LabelPlacement.Inside,
                LabelFormatString = "{0} кг/га",
                ValueField = "Value"
            };

            var categoryAxis = new CategoryAxis
            {
                Position = AxisPosition.Left,
                Title = "Культура"
            };
            categoryAxis.Labels.AddRange(labels);

            var valueAxis = new LinearAxis
            {
                Position = AxisPosition.Bottom,
                Title = "Урожайность (кг/га)",
                MinimumPadding = 0,
                AbsoluteMinimum = 0
            };

            plotModel.Series.Add(barSeries);
            plotModel.Axes.Add(categoryAxis);
            plotModel.Axes.Add(valueAxis);

            YieldChart.Model = plotModel;
        }

        private void LoadAnimalReport()
        {
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"SELECT 
    chip_id AS ""Чип ID"",
    animal_type AS ""Тип животного"",
    age AS ""Возраст"",
    gender AS ""Пол"",
    breed AS ""Порода"",
    color AS ""Окрас"",
    health_status AS ""Состояние здоровья"",
    date_chipped AS ""Дата чипирования"",
    notes AS ""Примечания""
FROM 
    animals
ORDER BY 
    chip_id;
";
                    NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    ReportDataGrid.ItemsSource = dataTable.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при генерации отчета: {ex.Message}");
            }
        }

        private void LoadCropReport()
        {
            try
            {
                using (NpgsqlConnection connection = new NpgsqlConnection(connectionString))
                {
                    connection.Open();
                    string query = @"SELECT 
    id AS ""ID культуры"",
    name AS ""Название культуры"",
    area AS ""Площадь посева (га)"",
    yield AS ""Урожайность (т/га)"",
    planting_date AS ""Дата посадки"",
    harvest_date AS ""Дата сбора урожая"",
    growth_stage AS ""Стадия роста"",
    notes AS ""Примечания"",
    seeds_or_fertilizers AS ""Семена или удобрения""
FROM 
    crops
ORDER BY 
    id;
";
                    NpgsqlDataAdapter adapter = new NpgsqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    ReportDataGrid.ItemsSource = dataTable.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при генерации отчета: {ex.Message}");
            }
        }
    }
}
