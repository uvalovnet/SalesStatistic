using Entities.Interfaces;
using Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Services
{
    public class DBService : IDBService
    {
        public async Task<List<Sale>> GetModelSales(DateTime year, Entities.Models.Model? model)
        {
            using var db = new DBContext();
            var sales = db.Sales.Where(x => x.SaleDate.Year == year.Year);
            if (model != null)
                sales = sales.Where(x => x.ModelId == model.ModelId);
            return await sales
                .Include(u => u.Model)
                .ThenInclude(u => u.Brand)
                .AsNoTracking().ToListAsync();
        }
        public async Task<List<Entities.Models.Model>> GetModels()
        {
            using var db = new DBContext();
            return await db.Models.AsNoTracking().ToListAsync();
        }
    }
}
