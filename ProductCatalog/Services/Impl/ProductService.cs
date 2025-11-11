using System.Collections.Generic;
using ProductCatalog.Entity;
using ProductCatalog.Repository;

namespace ProductCatalog.Services.Impl;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;

    public ProductService(IProductRepository productRepository, ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    public void CreateProduct(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Label))
            throw new System.ArgumentException("Le libellé du produit est obligatoire.");
        if (product.Price < 0) throw new System.ArgumentOutOfRangeException(nameof(product.Price));
        if (product.StockQty < 0) throw new System.ArgumentOutOfRangeException(nameof(product.StockQty));

        // Ensure category exists (avoid accidental detached instances)
        var cat = _categoryRepository.GetById(product.Category.Id);
        if (cat is null) throw new System.InvalidOperationException("Catégorie inexistante.");
        product.Category = cat;

        _productRepository.Add(product);
    }

    public IEnumerable<Product> GetAllProducts() => _productRepository.GetAll();

    public IEnumerable<Product> GetProductsByCategory(int categoryId) => _productRepository.GetByCategory(categoryId);

    public Product? GetMostExpensiveProduct() => _productRepository.GetMostExpensive();
}
