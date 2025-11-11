using System.Collections.Generic;
using System.Linq;
using ProductCatalog.Entity;

namespace ProductCatalog.Repository.Impl;

public class ProductRepository : ProductCatalog.Repository.IProductRepository
{
    private readonly List<Product> _products = new();

    public void Add(Product product) => _products.Add(product);

    public IEnumerable<Product> GetAll() => _products;

    public IEnumerable<Product> GetByCategory(int categoryId) => _products.Where(p => p.Category.Id == categoryId);

    public Product? GetMostExpensive() => _products.OrderByDescending(p => p.Price).FirstOrDefault();
}
