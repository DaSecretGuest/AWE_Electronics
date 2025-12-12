using AWE.DAL.Repositories.Interfaces;
using AWE.Domain.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AWE.Tests.TestData.FakeRepositories
{
    public class FakeProductRepository : IProductRepository
    {
        private readonly List<Product> _products = new();

        public Task AddAsync(Product product)
        {
            product.ProductId = _products.Count + 1;
            _products.Add(product);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            var p = _products.FirstOrDefault(x => x.ProductId == id);
            if (p != null) _products.Remove(p);
            return Task.CompletedTask;
        }

        public Task<IEnumerable<Product>> GetAllAsync()
            => Task.FromResult(_products.AsEnumerable());

        public Task<Product?> GetByIdAsync(int id)
            => Task.FromResult(_products.FirstOrDefault(x => x.ProductId == id));

        public Task UpdateAsync(Product product)
        {
            var p = _products.FirstOrDefault(x => x.ProductId == product.ProductId);
            if (p != null)
            {
                p.Name = product.Name;
                p.Stock = product.Stock;
                p.Price = product.Price;
            }
            return Task.CompletedTask;
        }
    }
}
