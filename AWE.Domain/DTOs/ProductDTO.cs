namespace AWE.Domain.DTOs;

public class ProductDTO
{
    public int ProductId { get; set; }           // Matches the domain model
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
}