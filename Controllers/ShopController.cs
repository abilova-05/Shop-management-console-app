using Controllers.Helpers;
using Domain.Models;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Extensions;
using Service.Services;

namespace Controllers;

public class ShopController
{
    private readonly ICategoryService _categoryService;
    private readonly IProductService _productService;

    public ShopController(ICategoryService categoryService, IProductService productService)
    {
        _categoryService = categoryService;
        _productService = productService;
    }

    public void Run()
    {
        while (true)
        {
            ShowMenu();
            string choice = ConsoleHelper.ReadString("Seçiminiz").Trim();

            if (choice == "0")
            {
                ConsoleHelper.Info("Proqram bağlandı. Sağ olun!");
                break;
            }

            HandleChoice(choice);

            Console.WriteLine();
            ConsoleHelper.Print("Menyuya qayıtmaq üçün Enter basın...", ConsoleColor.DarkGray);
            Console.ReadLine();
            Console.Clear();
        }
    }

    private static void ShowMenu()
    {
        ConsoleHelper.Print("========== SHOP APPLICATION ==========", ConsoleColor.Magenta);
        ConsoleHelper.Print("--- Kateqoriyalar ---", ConsoleColor.Cyan);
        ConsoleHelper.Print(" 1. Kateqoriya yarat", ConsoleColor.Cyan);
        ConsoleHelper.Print(" 2. Kateqoriyanı yenilə", ConsoleColor.Cyan);
        ConsoleHelper.Print(" 3. Kateqoriyanı sil", ConsoleColor.Cyan);
        ConsoleHelper.Print(" 4. Kateqoriyanı Id ilə göstər", ConsoleColor.Cyan);
        ConsoleHelper.Print(" 5. Kateqoriyaları ada görə sırala (A-Z)", ConsoleColor.Cyan);
        ConsoleHelper.Print(" 6. Kateqoriyaları ada görə axtar", ConsoleColor.Cyan);
        ConsoleHelper.Print(" 7. Bütün kateqoriyaları göstər", ConsoleColor.Cyan);
        ConsoleHelper.Print("--- Məhsullar ---", ConsoleColor.Yellow);
        ConsoleHelper.Print(" 8. Məhsul yarat", ConsoleColor.Yellow);
        ConsoleHelper.Print(" 9. Məhsulu yenilə", ConsoleColor.Yellow);
        ConsoleHelper.Print("10. Məhsulu sil", ConsoleColor.Yellow);
        ConsoleHelper.Print("11. Məhsulu Id ilə göstər", ConsoleColor.Yellow);
        ConsoleHelper.Print("12. Məhsulları ada görə axtar", ConsoleColor.Yellow);
        ConsoleHelper.Print("13. Məhsulları kateqoriya adına görə filtrlə", ConsoleColor.Yellow);
        ConsoleHelper.Print("14. Məhsulları qiymətə görə sırala (ucuzdan bahaya)", ConsoleColor.Yellow);
        ConsoleHelper.Print("15. Bütün məhsulları göstər", ConsoleColor.Yellow);
        ConsoleHelper.Print(" 0. Çıxış", ConsoleColor.Red);
        Console.WriteLine();
    }

    private void HandleChoice(string choice)
    {
        switch (choice)
        {
            case "1": Execute(CreateCategory); break;
            case "2": Execute(UpdateCategory); break;
            case "3": Execute(DeleteCategory); break;
            case "4": Execute(GetCategoryById); break;
            case "5": Execute(SortCategoriesByName); break;
            case "6": Execute(SearchCategoriesByName); break;
            case "7": Execute(GetAllCategories); break;
            case "8": Execute(CreateProduct); break;
            case "9": Execute(UpdateProduct); break;
            case "10": Execute(DeleteProduct); break;
            case "11": Execute(GetProductById); break;
            case "12": Execute(SearchProductsByName); break;
            case "13": Execute(FilterProductsByCategoryName); break;
            case "14": Execute(SortProductsByPrice); break;
            case "15": Execute(GetAllProducts); break;
            default: ConsoleHelper.Error(Messages.InvalidChoice); break;
        }
    }

    // Bütün əməliyyatlar bu metodun içindən keçir: xətanı bir yerdə tuturuq
    private static void Execute(Action action)
    {
        try
        {
            action();
        }
        catch (AppException ex)
        {
            ConsoleHelper.Error(ex.Message);
        }
        catch (Exception)
        {
            ConsoleHelper.Error(Messages.UnexpectedError);
        }
    }

    // ---------- Kateqoriya əməliyyatları ----------

    private void CreateCategory()
    {
        string name = ConsoleHelper.ReadString("Kateqoriya adı");
        var category = _categoryService.Create(name);
        ConsoleHelper.Success(Messages.CategoryCreated + category.Id);
    }

    private void UpdateCategory()
    {
        int id = ConsoleHelper.ReadInt("Kateqoriya Id");
        string name = ConsoleHelper.ReadString("Yeni ad");
        _categoryService.Update(id, name);
        ConsoleHelper.Success(Messages.CategoryUpdated);
    }

    private void DeleteCategory()
    {
        int id = ConsoleHelper.ReadInt("Silinəcək kateqoriya Id");
        _categoryService.Delete(id);
        ConsoleHelper.Success(Messages.CategoryDeleted);
    }

    private void GetCategoryById()
    {
        int id = ConsoleHelper.ReadInt("Kateqoriya Id");
        PrintCategories(new List<Category> { _categoryService.GetById(id) }, string.Empty);
    }

    private void SortCategoriesByName()
    {
        PrintCategories(_categoryService.SortByName(), Messages.CategoryListEmpty);
    }

    private void SearchCategoriesByName()
    {
        string text = ConsoleHelper.ReadString("Axtarış mətni");
        PrintCategories(_categoryService.SearchByName(text), Messages.NoCategoryFound);
    }

    private void GetAllCategories()
    {
        PrintCategories(_categoryService.GetAll(), Messages.CategoryListEmpty);
    }

    // ---------- Məhsul əməliyyatları ----------

    private void CreateProduct()
    {
        if (!ShowCategoriesForSelection()) return;

        string name = ConsoleHelper.ReadString("Məhsul adı");
        int count = ConsoleHelper.ReadUntilValid(
            () => ConsoleHelper.ReadInt("Say"), v => v.EnsureValidCount());
        decimal price = ConsoleHelper.ReadUntilValid(
            () => ConsoleHelper.ReadDecimal("Qiymət"), v => v.EnsureValidPrice());
        int categoryId = ConsoleHelper.ReadInt("Kateqoriya Id");

        var product = _productService.Create(name, count, price, categoryId);
        ConsoleHelper.Success(Messages.ProductCreated + product.Id);
    }

    private void UpdateProduct()
    {
        int id = ConsoleHelper.ReadInt("Məhsul Id");
        _productService.GetById(id); // məhsul yoxdursa, boş yerə sual verməyək
        if (!ShowCategoriesForSelection()) return;

        string name = ConsoleHelper.ReadString("Yeni ad");
        int count = ConsoleHelper.ReadUntilValid(
            () => ConsoleHelper.ReadInt("Yeni say"), v => v.EnsureValidCount());
        decimal price = ConsoleHelper.ReadUntilValid(
            () => ConsoleHelper.ReadDecimal("Yeni qiymət"), v => v.EnsureValidPrice());
        int categoryId = ConsoleHelper.ReadInt("Yeni kateqoriya Id");

        _productService.Update(id, name, count, price, categoryId);
        ConsoleHelper.Success(Messages.ProductUpdated);
    }

    private void DeleteProduct()
    {
        int id = ConsoleHelper.ReadInt("Silinəcək məhsul Id");
        _productService.Delete(id);
        ConsoleHelper.Success(Messages.ProductDeleted);
    }

    private void GetProductById()
    {
        int id = ConsoleHelper.ReadInt("Məhsul Id");
        var p = _productService.GetById(id);

        ConsoleHelper.Print($"Id        : {p.Id}", ConsoleColor.White);
        ConsoleHelper.Print($"Ad        : {p.Name}", ConsoleColor.White);
        ConsoleHelper.Print($"Say       : {p.Count}", ConsoleColor.White);
        ConsoleHelper.Print($"Qiymət    : {p.Price:F2}", ConsoleColor.White);
        ConsoleHelper.Print($"Kateqoriya: {p.Category.Name}", ConsoleColor.White);
        ConsoleHelper.Print($"Tarix     : {p.CreatedDate:dd.MM.yyyy HH:mm}", ConsoleColor.White);
    }

    private void SearchProductsByName()
    {
        string text = ConsoleHelper.ReadString("Axtarış mətni");
        PrintProducts(_productService.SearchByName(text), Messages.NoProductFound);
    }

    private void FilterProductsByCategoryName()
    {
        string name = ConsoleHelper.ReadString("Kateqoriya adı (tam)");
        PrintProducts(_productService.FilterByCategoryName(name), Messages.CategoryHasNoProducts);
    }

    private void SortProductsByPrice()
    {
        PrintProducts(_productService.SortByPrice(), Messages.ProductListEmpty);
    }

    private void GetAllProducts()
    {
        PrintProducts(_productService.GetAll(), Messages.ProductListEmpty);
    }

    // ---------- Çıxış (print) köməkçiləri ----------

    // Məhsul yaradanda/yeniləyəndə mövcud kateqoriyaları göstərir
    private bool ShowCategoriesForSelection()
    {
        var categories = _categoryService.GetAll();
        if (categories.Count == 0)
        {
            ConsoleHelper.Warning(Messages.NoCategoriesYet);
            return false;
        }
        PrintCategories(categories, string.Empty);
        Console.WriteLine();
        return true;
    }

    private static void PrintCategories(List<Category> categories, string emptyMessage)
    {
        if (categories.Count == 0)
        {
            ConsoleHelper.Warning(emptyMessage);
            return;
        }

        ConsoleHelper.Print($"{"Id",-5}{"Ad",-32}{"Yaradılma tarixi",-20}", ConsoleColor.Green);
        foreach (var c in categories)
            Console.WriteLine($"{c.Id,-5}{c.Name,-32}{c.CreatedDate:dd.MM.yyyy HH:mm}");
    }

    private static void PrintProducts(List<Product> products, string emptyMessage)
    {
        if (products.Count == 0)
        {
            ConsoleHelper.Warning(emptyMessage);
            return;
        }

        ConsoleHelper.Print(
            $"{"Id",-5}{"Ad",-32}{"Say",-8}{"Qiymət",-12}{"Kateqoriya",-32}{"Tarix",-17}",
            ConsoleColor.Green);
        foreach (var p in products)
            Console.WriteLine(
                $"{p.Id,-5}{p.Name,-32}{p.Count,-8}{p.Price,-12:F2}{p.Category.Name,-32}{p.CreatedDate:dd.MM.yyyy HH:mm}");
    }
}
