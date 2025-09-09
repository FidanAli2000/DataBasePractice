namespace DataBasePractice.Entities;

public class Order
{
    public int Id { get; set; }
    public string? OrderName { get; set; }

    public List<Product>? Products { get; set; }

}
