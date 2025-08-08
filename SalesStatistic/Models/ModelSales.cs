using Entities.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SalesStatistic.Models
{
    internal class ModelSales
    {
        public string BrandName { get; set; }
        public string ModelName { get; set; }
        public decimal January { get; set; }
        public decimal February { get; set; }
        public decimal March { get; set; }
        public decimal April { get; set; }
        public decimal May { get; set; }
        public decimal June { get; set; }
        public decimal July { get; set; }
        public decimal August { get; set; }
        public decimal September { get; set; }
        public decimal October { get; set; }
        public decimal November { get; set; }
        public decimal December { get; set; }
        public decimal Total { get; set; }

        public static async Task<List<ModelSales>> MapSalesToModelSales(List<Sale> sales)
        {
            var groupedSales = sales
                .GroupBy(s => new { s.Model.Brand.BrandName, s.Model.ModelName })
                .Select(g => new ModelSales
                {
                    BrandName = g.Key.BrandName,
                    ModelName = g.Key.ModelName,
                    January = g.Where(s => s.SaleDate.Month == 1).Sum(s => s.SalePrice),
                    February = g.Where(s => s.SaleDate.Month == 2).Sum(s => s.SalePrice),
                    March = g.Where(s => s.SaleDate.Month == 3).Sum(s => s.SalePrice),
                    April = g.Where(s => s.SaleDate.Month == 4).Sum(s => s.SalePrice),
                    May = g.Where(s => s.SaleDate.Month == 5).Sum(s => s.SalePrice),
                    June = g.Where(s => s.SaleDate.Month == 6).Sum(s => s.SalePrice),
                    July = g.Where(s => s.SaleDate.Month == 7).Sum(s => s.SalePrice),
                    August = g.Where(s => s.SaleDate.Month == 8).Sum(s => s.SalePrice),
                    September = g.Where(s => s.SaleDate.Month == 9).Sum(s => s.SalePrice),
                    October = g.Where(s => s.SaleDate.Month == 10).Sum(s => s.SalePrice),
                    November = g.Where(s => s.SaleDate.Month == 11).Sum(s => s.SalePrice),
                    December = g.Where(s => s.SaleDate.Month == 12).Sum(s => s.SalePrice)
                })
                .OrderBy(m => m.BrandName)
                .ThenBy(m => m.ModelName)
                .ToList();

            foreach (var modelSales in groupedSales)
            {
                modelSales.Total = modelSales.January + modelSales.February + modelSales.March +
                                  modelSales.April + modelSales.May + modelSales.June +
                                  modelSales.July + modelSales.August + modelSales.September +
                                  modelSales.October + modelSales.November + modelSales.December;
            }

            return groupedSales;
        }
    }
}
