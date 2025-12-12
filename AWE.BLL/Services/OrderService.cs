using AWE.BLL.Interfaces;
using AWE.DAL.Repositories.Interfaces;
using AWE.Domain.Entities;
using AWE.Domain.Enums;
using AWE.BLL.Validators;

using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AWE.BLL.Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepo;
        private readonly IProductRepository _productRepo;

        public OrderService(IOrderRepository orderRepo, IProductRepository productRepo)
        {
            _orderRepo = orderRepo;
            _productRepo = productRepo;
        }

        public async Task<Order> CreateOrderAsync(Order order)
        {
            if (order == null) throw new ArgumentNullException(nameof(order));
            OrderValidator.Validate(order);

            // Simple business rule: ensure stock exists for each item
            foreach (var item in order.Items)
            {
                var product = await _productRepo.GetByIdAsync(item.ProductId);
                if (product == null)
                    throw new InvalidOperationException($"Product {item.ProductId} not found.");

                if (product.Stock < item.Quantity)
                    throw new InvalidOperationException($"Not enough stock for product {product.ProductId}.");

                // set unit price snapshot
                item.UnitPrice = product.Price;
            }

            await _orderRepo.AddAsync(order);
            return order;
        }

        public async Task CancelOrderAsync(int id)
        {
            var order = await _orderRepo.GetByIdAsync(id);
            if (order == null) throw new InvalidOperationException("Order not found.");
            order.Status = OrderStatus.Cancelled;
            await _orderRepo.UpdateAsync(order);
        }

        public async Task<IEnumerable<Order>> GetAllAsync() => await _orderRepo.GetAllAsync();

        public async Task<Order?> GetByIdAsync(int id) => await _orderRepo.GetByIdAsync(id);

        public async Task<IEnumerable<Order>> GetByCustomerIdAsync(int customerId) =>
            await _orderRepo.GetByCustomerIdAsync(customerId);

        public async Task UpdateAsync(Order order)
        {
            OrderValidator.Validate(order);
            await _orderRepo.UpdateAsync(order);
        }
    }
}
