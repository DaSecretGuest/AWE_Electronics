using System;
using System.Linq;
using AWE.Domain.Entities;

namespace AWE.BLL.Validators
{
    public static class OrderValidator
    {
        /// <summary>
        /// Validates an Order object. Throws ArgumentException/ArgumentNullException on invalid data.
        /// This method name matches what services call: OrderValidator.Validate(order)
        /// </summary>
        public static void Validate(Order order)
        {
            if (order == null) throw new ArgumentNullException(nameof(order));

            if (order.Items == null || !order.Items.Any())
                throw new ArgumentException("Order must contain at least one item.", nameof(order.Items));

            foreach (var item in order.Items)
            {
                if (item == null) throw new ArgumentException("Order contains a null item.", nameof(order.Items));
                if (item.Quantity <= 0) throw new ArgumentException("Order item quantity must be greater than zero.");
                if (item.UnitPrice < 0) throw new ArgumentException("Order item unit price cannot be negative.");
            }
        }
    }
}
