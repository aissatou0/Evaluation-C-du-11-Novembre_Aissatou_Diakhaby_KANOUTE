using System.Collections.Generic;
using ProductCatalog.Entity;

namespace ProductCatalog.Services;

public interface ICategoryService
{
    void CreateCategory(Category category);
    IEnumerable<Category> GetAllCategories();
    Category? FindById(int id);
    Category? FindByLabel(string label);
}
