using ClosedXML.Excel;
using Entities.Interfaces;
using Entities.Models;
using Infrastructure.Services;
using Microsoft.Win32;
using SalesStatistic.Helpers;
using SalesStatistic.Models;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace SalesStatistic
{
    public partial class MainWindow : Window
    {
        private List<ModelSales> modelSales;
        private List<Model> models;
        private IDBService service;
        public MainWindow()
        {
            InitializeComponent();
            service = new DBService();
            models = Task.Run(() => service.GetModels()).Result;
            Loaded += MainWindow_Loaded;
        }
        private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            YearComboBox.ItemsSource = Enumerable.Range(2018, 6).ToList();
            YearComboBox.SelectedItem = DateTime.Now.Year - 1;

            ModelFilterComboBox.ItemsSource = models;
            await LoadSalesData();
        }

        private async void FilterCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            ModelFilterComboBox.IsEnabled = true;
        }

        private async void FilterCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            ModelFilterComboBox.IsEnabled = false;
        }

        private async Task LoadSalesData()
        {
            if (YearComboBox.SelectedItem == null) return;

            DateTime selectedYear = new DateTime((int)YearComboBox.SelectedItem, 1, 1);
            Model selectedModel = FilterCheckBox.IsChecked == true ? (Model)ModelFilterComboBox.SelectedItem : null;

            var sales = await service.GetModelSales(selectedYear, selectedModel);
            modelSales = await ModelSales.MapSalesToModelSales(sales);
            SalesDataGrid.ItemsSource = modelSales;
            SalesDataGrid.UpdateLayout();

            await ApplyCellColoring();
        }

        private async Task ApplyCellColoring()
        {
            foreach (var item in SalesDataGrid.Items)
            {
                var row = SalesDataGrid.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;
                if (row != null)
                {
                    for (int i = 1; i < SalesDataGrid.Columns.Count; i++)
                    {
                        var cell = GetCell(row, i);
                        if (cell != null)
                        {
                            var column = SalesDataGrid.Columns[i];
                            var property = column.SortMemberPath;
                            var value = (decimal)item.GetType().GetProperty(property).GetValue(item);

                            if (value > 25000000m)
                            {
                                cell.Background = Brushes.LightGreen;
                            }
                            else
                            {
                                cell.Background = Brushes.White;
                            }
                        }
                    }
                }
            }
        }

        private DataGridCell GetCell(DataGridRow row, int columnIndex)
        {
            if (row != null)
            {
                var presenter = GetVisualChild<DataGridCellsPresenter>(row);
                if (presenter != null)
                {
                    var cell = presenter.ItemContainerGenerator.ContainerFromIndex(columnIndex) as DataGridCell;
                    if (cell == null)
                    {
                        SalesDataGrid.ScrollIntoView(row, SalesDataGrid.Columns[columnIndex]);
                        cell = presenter.ItemContainerGenerator.ContainerFromIndex(columnIndex) as DataGridCell;
                    }
                    return cell;
                }
            }
            return null;
        }

        private static T GetVisualChild<T>(Visual parent) where T : Visual
        {
            T child = default;
            int numVisuals = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < numVisuals; i++)
            {
                var v = VisualTreeHelper.GetChild(parent, i) as Visual;
                child = v as T ?? GetVisualChild<T>(v);
                if (child != null)
                {
                    break;
                }
            }
            return child;
        }

        private async void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            if (modelSales == null || !modelSales.Any())
            {
                MessageBox.Show("Нет данных для экспорта", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var saveFileDialog = new SaveFileDialog
            {
                Filter = "Excel файлы (*.xlsx)|*.xlsx",
                FileName = $"Продажи автомобилей за {YearComboBox.SelectedItem} год.xlsx"
            };

            if (saveFileDialog.ShowDialog() == true)
            {
                try
                {
                    await ExcelHelper.ExportStatisticToExcel(modelSales, saveFileDialog.FileName);

                    MessageBox.Show("Данные успешно экспортированы в Excel", "Успех",
                                  MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при экспорте данных: {ex.Message}", "Ошибка",
                                  MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        

        private async void FilterButton_Click(object sender, RoutedEventArgs e)
        {
            await LoadSalesData();
        }
    }
}