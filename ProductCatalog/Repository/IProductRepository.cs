using System.Collections.Generic;
using ProductCatalog.Entity;

namespace ProductCatalog.Repository;

public interface IProductRepository
{
    void Add(Product product);
    IEnumerable<Product> GetAll();
    IEnumerable<Product> GetByCategory(int categoryId);
    Product? GetMostExpensive();
}
