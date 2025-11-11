using Microsoft.Extensions.DependencyInjection;
using ProductCatalog.Repository;
using ProductCatalog.Repository.Impl;
using ProductCatalog.Services;
using ProductCatalog.Services.Impl;
using ProductCatalog.Views;

namespace ProductCatalog;

class Program
{
    static void Main(string[] args)
    {
        // IoC container
        var services = new ServiceCollection();
        services.AddSingleton<ICategoryRepository, CategoryRepository>();
        services.AddSingleton<IProductRepository, ProductRepository>();
        services.AddSingleton<ICategoryService, CategoryService>();
        services.AddSingleton<IProductService, ProductService>();
        services.AddTransient<ConsoleView>();

        var provider = services.BuildServiceProvider();
        var view = provider.GetRequiredService<ConsoleView>();
        view.Run();
    }
}
