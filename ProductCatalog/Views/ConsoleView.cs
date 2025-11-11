using ProductCatalog.Entity;
using ProductCatalog.Services;

namespace ProductCatalog.Views;

public class ConsoleView
{
    private readonly ICategoryService _categoryService;
    private readonly IProductService _productService;

    public ConsoleView(ICategoryService categoryService, IProductService productService)
    {
        _categoryService = categoryService;
        _productService = productService;
    }

    public void Run()
    {
        while (true)
        {
            ShowMenu();
            Console.Write("Votre choix: ");
            var input = Console.ReadLine();
            Console.WriteLine();
            switch (input)
            {
                case "1": AddCategory(); break;
                case "2": ListCategories(); break;
                case "3": AddProduct(); break;
                case "4": ListProducts(); break;
                case "5": ListProductsByCategory(); break;
                case "6": ShowMostExpensiveProduct(); break;
                case "7": Console.WriteLine("Au revoir!"); return;
                default: Console.WriteLine("Choix invalide."); break;
            }

            Console.WriteLine();
        }
    }

    private void ShowMenu()
    {
        Console.WriteLine("=== MENU PRODUITS ===");
        Console.WriteLine("1) Ajouter Catégorie");
        Console.WriteLine("2) Lister Catégories");
        Console.WriteLine("3) Ajouter Produit");
        Console.WriteLine("4) Lister Produits");
        Console.WriteLine("5) Lister les produits par catégorie");
        Console.WriteLine("6) Produit le plus cher");
        Console.WriteLine("7) Quitter");
        Console.WriteLine();
    }

    private void AddCategory()
    {
        Console.Write("Libellé de la catégorie: ");
        var label = Console.ReadLine() ?? string.Empty;
        try
        {
            _categoryService.CreateCategory(new Category(label));
            Console.WriteLine("Catégorie ajoutée.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur: {ex.Message}");
        }
    }

    private void ListCategories()
    {
        var categories = _categoryService.GetAllCategories().ToList();
        if (!categories.Any()) { Console.WriteLine("Aucune catégorie."); return; }
        Console.WriteLine("-- Catégories --");
        foreach (var c in categories) Console.WriteLine($"{c.Id}. {c.Label}");
    }

    private void AddProduct()
    {
        var categories = _categoryService.GetAllCategories().ToList();
        if (!categories.Any()) { Console.WriteLine("Ajoutez d'abord une catégorie."); return; }

        Console.Write("Libellé du produit: ");
        var label = Console.ReadLine() ?? string.Empty;

        Console.Write("Prix: ");
        if (!decimal.TryParse(Console.ReadLine(), out var price)) { Console.WriteLine("Prix invalide."); return; }

        Console.Write("Quantité en stock: ");
        if (!int.TryParse(Console.ReadLine(), out var qty)) { Console.WriteLine("Quantité invalide."); return; }

        Console.WriteLine("Choisir la catégorie (Id):");
        foreach (var c in categories) Console.WriteLine($"{c.Id}. {c.Label}");
        if (!int.TryParse(Console.ReadLine(), out var catId)) { Console.WriteLine("Id invalide."); return; }

        var cat = _categoryService.FindById(catId);
        if (cat is null) { Console.WriteLine("Catégorie introuvable."); return; }

        try
        {
            var p = new Product(label, price, qty, cat);
            _productService.CreateProduct(p);
            Console.WriteLine("Produit ajouté.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur: {ex.Message}");
        }
    }

    private void ListProducts()
    {
        var products = _productService.GetAllProducts().ToList();
        if (!products.Any()) { Console.WriteLine("Aucun produit."); return; }
        Console.WriteLine("-- Produits --");
        foreach (var p in products) Console.WriteLine(p);
    }

    private void ListProductsByCategory()
    {
        var categories = _categoryService.GetAllCategories().ToList();
        if (!categories.Any()) { Console.WriteLine("Aucune catégorie."); return; }
        Console.WriteLine("Choisir la catégorie (Id):");
        foreach (var c in categories) Console.WriteLine($"{c.Id}. {c.Label}");

        if (!int.TryParse(Console.ReadLine(), out var catId)) { Console.WriteLine("Id invalide."); return; }

        var list = _productService.GetProductsByCategory(catId).ToList();
        if (!list.Any()) { Console.WriteLine("Aucun produit pour cette catégorie."); return; }

        Console.WriteLine("-- Produits par catégorie --");
        foreach (var p in list) Console.WriteLine(p);
    }

    private void ShowMostExpensiveProduct()
    {
        var p = _productService.GetMostExpensiveProduct();
        Console.WriteLine(p is null ? "Aucun produit." : $"Produit le plus cher: {p}");
    }
}
