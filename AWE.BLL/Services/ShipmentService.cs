using AWE.BLL.Interfaces;
using AWE.DAL.Repositories.Interfaces;
using AWE.Domain.Entities;
using AWE.Domain.Enums;
using System;
using System.Threading.Tasks;

namespace AWE.BLL.Services
{
    public class ShipmentService : IShipmentService
    {
        private readonly IOrderRepository _orderRepo;

        public ShipmentService(IOrderRepository orderRepo) => _orderRepo = orderRepo;

        public async Task<Shipment> CreateShipmentAsync(int orderId, string carrier, string trackingNumber)
        {
            var order = await _orderRepo.GetByIdAsync(orderId);
            if (order == null) throw new InvalidOperationException("Order not found.");
            if (order.Status == OrderStatus.Cancelled) throw new InvalidOperationException("Can't ship cancelled order.");

            var shipment = new Shipment
            {
                OrderId = orderId,
                Carrier = carrier,
                TrackingNumber = trackingNumber,
                ShippedAt = DateTime.UtcNow
            };

            // In a fuller implementation you would persist the shipment entity via a ShipmentRepository.
            // For now we just mark the order as Shipped and update it.
            order.Status = OrderStatus.Shipped;
            await _orderRepo.UpdateAsync(order);

            return shipment;
        }
    }
}
