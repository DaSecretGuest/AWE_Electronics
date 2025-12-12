using AWE.Domain.Entities;

namespace AWE.Domain.DTOs
{
    public class OrderRequest
    {
        public int CustomerId { get; set; }
        public List<OrderItem> Items { get; set; } = new();
    }
}