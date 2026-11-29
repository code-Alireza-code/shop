namespace Shop.Api.Entities;

public class Inventory
{
    public int ProductId { get; set; }
    public int Quantity { get; set; }
    public DateTime UpdatedAt { get; set; }
}
