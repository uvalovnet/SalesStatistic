using Entities.Models;

namespace Entities.Interfaces
{
    public interface IDBService
    {
        async Task<List<Sale>> GetModelSales(DateTime year, Entities.Models.Model? model) { return null; }
        async Task<List<Model>> GetModels() { return null; }
    }
}
