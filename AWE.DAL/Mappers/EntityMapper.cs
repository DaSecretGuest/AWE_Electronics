using AWE.Domain.Entities;
using AWE.Domain.DTOs;  

namespace AWE.DAL.Mappers
{
    public static class ProductMapper
    {
        public static ProductDTO ToDTO(Product entity)
        {
            return new ProductDTO
            {
                ProductId = entity.ProductId,
                Name = entity.Name,
                Price = entity.Price,
                Stock = entity.Stock
            };
        }
    }
}
