using System.Collections.Generic;
using ProductCatalog.Entity;

namespace ProductCatalog.Repository;

public interface ICategoryRepository
{
    void Add(Category category);
    IEnumerable<Category> GetAll();
    Category? GetById(int id);
    Category? GetByLabel(string label);
}
