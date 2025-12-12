using AWE.DAL.Repositories.Interfaces;
using AWE.Domain.Entities;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AWE.Tests.TestData.FakeRepositories
{
    public class FakeOrderRepository : IOrderRepository
    {
        private readonly List<Order> _orders = new();

        public Task AddAsync(Order order)
        {
            order.OrderId = _orders.Count + 1;
            _orders.Add(order);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            var o = _orders.FirstOrDefault(x => x.OrderId == id);
            if (o != null) _orders.Remove(o);
            return Task.CompletedTask;
        }

        public Task<IEnumerable<Order>> GetAllAsync()
            => Task.FromResult(_orders.AsEnumerable());

        public Task<Order?> GetByIdAsync(int id)
            => Task.FromResult(_orders.FirstOrDefault(x => x.OrderId == id));

        public Task<IEnumerable<Order>> GetByCustomerIdAsync(int userId)
            => Task.FromResult(_orders.Where(x => x.UserId == userId).AsEnumerable());

        public Task UpdateAsync(Order order)
        {
            var o = _orders.FirstOrDefault(x => x.OrderId == order.OrderId);
            if (o != null)
            {
                o.UserId = order.UserId;
                o.Items = order.Items;
            }
            return Task.CompletedTask;
        }
    }
}
