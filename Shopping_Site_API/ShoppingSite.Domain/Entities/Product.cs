namespace ShoppingSite.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Image { get; set; } = string.Empty;
    public Rating Rating { get; set; } = new();
    public int Stock { get; set; }
}

public class Rating
{
    public double Rate { get; set; }
    public int Count { get; set; }
}
