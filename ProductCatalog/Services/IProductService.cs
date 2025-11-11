using System.Collections.Generic;
using ProductCatalog.Entity;

namespace ProductCatalog.Services;

public interface IProductService
{
    void CreateProduct(Product product);
    IEnumerable<Product> GetAllProducts();
    IEnumerable<Product> GetProductsByCategory(int categoryId);
    Product? GetMostExpensiveProduct();
}
