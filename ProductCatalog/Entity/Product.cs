namespace ProductCatalog.Entity;

public class Product
{
    private static int _counter = 0;

    public int Id { get; private set; }
    public string Label { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQty { get; set; }
    public Category Category { get; set; } = new Category("Unknown");

    public decimal StockAmount => Price * StockQty;

    public Product()
    {
        Id = ++_counter;
    }

    public Product(string label, decimal price, int stockQty, Category category) : this()
    {
        Label = label;
        Price = price;
        StockQty = stockQty;
        Category = category;
    }

    public override string ToString()
        => $"Product [Id={Id}, Label={Label}, Price={Price:0.##}, Qty={StockQty}, Category={Category.Label}, StockAmount={StockAmount:0.##}]";
}
