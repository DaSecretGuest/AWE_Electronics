using Microsoft.EntityFrameworkCore;
using AWE.DAL.DbContextFolder;
using AWE.DAL.Repositories.Interfaces;
using AWE.Domain.Entities;

namespace AWE.DAL.Repositories.Implementations
{
    public class ProductRepository : IProductRepository
    {
        private readonly AweDbContext _context;

        public ProductRepository(AweDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(Product entity)
        {
            await _context.Products.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.Products.FindAsync(id);
            if (entity != null)
            {
                _context.Products.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<Product> GetByIdAsync(int id)
        {
            return await _context.Products.FindAsync(id);
        }

        public async Task UpdateAsync(Product entity)
        {
            _context.Products.Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}
