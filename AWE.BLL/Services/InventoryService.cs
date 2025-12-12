using AWE.BLL.Interfaces;
using AWE.DAL.Repositories.Interfaces;
using AWE.Domain.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AWE.BLL.Validators;

namespace AWE.BLL.Services
{
    public class InventoryService : IInventoryService
    {
        private readonly IProductRepository _productRepo;
        public InventoryService(IProductRepository productRepo) => _productRepo = productRepo;

        public async Task AddAsync(Product product)
        {
            ProductValidator.Validate(product);
            await _productRepo.AddAsync(product);
        }

        public decimal CalculateInventoryValue(IEnumerable<Product> products)
        {
            if (products == null) return 0m;
            return products.Sum(p => p.Price * p.Stock);
        }

        public async Task DeleteAsync(int id)
        {
            await _productRepo.DeleteAsync(id);
        }

        public async Task<IEnumerable<Product>> GetAllAsync() => await _productRepo.GetAllAsync();

        public async Task<Product?> GetByIdAsync(int id) => await _productRepo.GetByIdAsync(id);

        public async Task UpdateAsync(Product product)
        {
            ProductValidator.Validate(product);
            await _productRepo.UpdateAsync(product);
        }
    }
}
