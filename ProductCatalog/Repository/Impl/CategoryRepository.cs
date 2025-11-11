using System.Collections.Generic;
using System.Linq;
using ProductCatalog.Entity;

namespace ProductCatalog.Repository.Impl;

public class CategoryRepository : ProductCatalog.Repository.ICategoryRepository
{
    private readonly List<Category> _categories = new();

    public void Add(Category category) => _categories.Add(category);

    public IEnumerable<Category> GetAll() => _categories;

    public Category? GetById(int id) => _categories.FirstOrDefault(c => c.Id == id);

    public Category? GetByLabel(string label) => _categories.FirstOrDefault(c => c.Label.Equals(label, System.StringComparison.OrdinalIgnoreCase));
}
