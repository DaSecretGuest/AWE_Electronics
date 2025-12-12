using AWE.Domain.Enums;
using System;
using System.Collections.Generic;

namespace AWE.Domain.Entities
{
    public class Order
    {
        public int OrderId { get; set; }

        // FK
        public int UserId { get; set; }
        public User User { get; set; }

        // Order items
        public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

        // REQUIRED BY ReportService
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;

        // REQUIRED: ReportService uses o.Total
        public decimal Total => Items.Sum(i => i.Quantity * i.UnitPrice);
    }
}
