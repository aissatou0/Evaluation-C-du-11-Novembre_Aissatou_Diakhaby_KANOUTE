namespace ProductCatalog.Entity;

public class Category
{
    private static int _counter = 0;

    public int Id { get; private set; }
    public string Label { get; set; } = string.Empty;

    public Category()
    {
        Id = ++_counter;
    }

    public Category(string label) : this()
    {
        Label = label;
    }

    public override string ToString() => $"Category [Id={Id}, Label={Label}]";
}
