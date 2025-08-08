using ClosedXML.Excel;
using Microsoft.Win32;
using SalesStatistic.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace SalesStatistic.Helpers
{
    internal class ExcelHelper
    {
        public static async Task ExportStatisticToExcel(List<ModelSales> sales, string fileName)
        {
            using (var workbook = new XLWorkbook())
            {
                var worksheet = workbook.Worksheets.Add("Продажи");
            
                var headerStyle = workbook.Style;
                headerStyle.Font.Bold = true;
                headerStyle.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                worksheet.Range("A1:N1").Style = headerStyle;
            
            
                worksheet.Cell(1, 1).Value = "Модель";
                worksheet.Cell(1, 2).Value = "Январь";
                worksheet.Cell(1, 3).Value = "Февраль";
                worksheet.Cell(1, 4).Value = "Март";
                worksheet.Cell(1, 5).Value = "Апрель";
                worksheet.Cell(1, 6).Value = "Май";
                worksheet.Cell(1, 7).Value = "Июнь";
                worksheet.Cell(1, 8).Value = "Июль";
                worksheet.Cell(1, 9).Value = "Август";
                worksheet.Cell(1, 10).Value = "Сентябрь";
                worksheet.Cell(1, 11).Value = "Октябрь";
                worksheet.Cell(1, 12).Value = "Ноябрь";
                worksheet.Cell(1, 13).Value = "Декабрь";
                worksheet.Cell(1, 14).Value = "Итого";
            
                for (int i = 0; i < sales.Count; i++)
                {
                    var row = i + 2;
                    var item = sales[i];
            
                    worksheet.Cell(row, 1).Value = $"{item.BrandName} {item.ModelName}";
                    worksheet.Cell(row, 2).Value = item.January;
                    worksheet.Cell(row, 3).Value = item.February;
                    worksheet.Cell(row, 4).Value = item.March;
                    worksheet.Cell(row, 5).Value = item.April;
                    worksheet.Cell(row, 6).Value = item.May;
                    worksheet.Cell(row, 7).Value = item.June;
                    worksheet.Cell(row, 8).Value = item.July;
                    worksheet.Cell(row, 9).Value = item.August;
                    worksheet.Cell(row, 10).Value = item.September;
                    worksheet.Cell(row, 11).Value = item.October;
                    worksheet.Cell(row, 12).Value = item.November;
                    worksheet.Cell(row, 13).Value = item.December;
                    worksheet.Cell(row, 14).Value = item.Total;
            
                    for (int col = 2; col <= 14; col++)
                    {
                        var cell = worksheet.Cell(row, col);
                        if (cell.TryGetValue(out decimal value) && value > 25000000m)
                        {
                            cell.Style.Fill.SetBackgroundColor(XLColor.LightGreen);
                        }
                    }
                }
            
                worksheet.Columns().AdjustToContents();
            
                workbook.SaveAs(fileName);
            }
                    
        }
    }
}
