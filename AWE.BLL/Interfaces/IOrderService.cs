using AWE.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AWE.BLL.Interfaces
{
    public interface IOrderService
    {
        Task<Order> CreateOrderAsync(Order order);
        Task<Order?> GetByIdAsync(int id);
        Task<IEnumerable<Order>> GetByCustomerIdAsync(int customerId);
        Task<IEnumerable<Order>> GetAllAsync();
        Task UpdateAsync(Order order);
        Task CancelOrderAsync(int id);
    }
}
