namespace AWE.Domain.Entities
{
    public class Product
    {
        public int ProductId { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }  // REQUIRED BY INVENTORY SERVICE
        public int Stock { get; set; }
    }
}
