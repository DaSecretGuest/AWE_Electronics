using AWE.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AWE.BLL.Interfaces
{
    public interface IInventoryService
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
        decimal CalculateInventoryValue(IEnumerable<Product> products);
    }
}
