using System.Collections.Generic;
using ProductCatalog.Entity;
using ProductCatalog.Repository;

namespace ProductCatalog.Services.Impl;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _repository;

    public CategoryService(ICategoryRepository repository)
        => _repository = repository;

    public void CreateCategory(Category category)
    {
        // Simple validation enforcing SOLID SRP: validation stays here
        if (string.IsNullOrWhiteSpace(category.Label))
            throw new System.ArgumentException("Le libellé de la catégorie est obligatoire.");
        if (_repository.GetByLabel(category.Label) is not null)
            throw new System.InvalidOperationException("Cette catégorie existe déjà.");

        _repository.Add(category);
    }

    public IEnumerable<Category> GetAllCategories() => _repository.GetAll();

    public Category? FindById(int id) => _repository.GetById(id);

    public Category? FindByLabel(string label) => _repository.GetByLabel(label);
}
