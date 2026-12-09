using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Extensions;

namespace Service.Services;

public class ProductService : IProductService
{
    private readonly IBaseRepository<Product> _productRepo;
    private readonly IBaseRepository<Category> _categoryRepo;

    public ProductService(IBaseRepository<Product> productRepo, IBaseRepository<Category> categoryRepo)
    {
        _productRepo = productRepo;
        _categoryRepo = categoryRepo;
    }

    public Product Create(string name, int count, decimal price, int categoryId)
    {
        string newName = ValidateName(name);
        int validCount = count.EnsureValidCount();
        decimal validPrice = price.EnsureValidPrice();
        var category = GetCategory(categoryId);

        CheckNameIsUnique(newName, 0);

        var product = new Product
        {
            Name = newName,
            Count = validCount,
            Price = validPrice,
            Category = category
        };

        _productRepo.Create(product);
        return product;
    }

    public Product Update(int id, string name, int count, decimal price, int categoryId)
    {
        var product = GetById(id);

        string newName = ValidateName(name);
        int newCount = count.EnsureValidCount();
        decimal newPrice = price.EnsureValidPrice();
        var newCategory = GetCategory(categoryId);

        CheckNameIsUnique(newName, id);

        product.Name = newName;
        product.Count = newCount;
        product.Price = newPrice;
        product.Category = newCategory;

        _productRepo.Update(product);
        return product;
    }

    public void Delete(int id)
    {
        var product = GetById(id);
        _productRepo.Delete(product);
    }

    public Product GetById(int id)
    {
        id.EnsureValidId();
        return _productRepo.GetById(id) ?? throw new NotFoundException(Messages.ProductNotFound);
    }

    public List<Product> SearchByName(string text)
    {
        string search = text.EnsureNotEmpty(Messages.SearchTextEmpty)
                            .NormalizeSpaces();

        return _productRepo.GetAll()
            .Where(p => p.Name.ContainsIgnoreCase(search))
            .ToList();
    }

    public List<Product> FilterByCategoryName(string categoryName)
    {
        string name = categoryName.EnsureNotEmpty(Messages.CategoryNameEmpty)
                                  .NormalizeSpaces();

        bool categoryExists = _categoryRepo.GetAll().Any(c => c.Name.EqualsIgnoreCase(name));
        if (!categoryExists)
            throw new NotFoundException(Messages.CategoryNameNotFound);

        return _productRepo.GetAll()
            .Where(p => p.Category.Name.EqualsIgnoreCase(name))
            .ToList();
    }

    public List<Product> SortByPrice()
    {
        return _productRepo.GetAll().OrderBy(p => p.Price).ToList();
    }

    public List<Product> GetAll()
    {
        return _productRepo.GetAll();
    }

    private static string ValidateName(string name)
    {
        return name.EnsureValidName()
                   .NormalizeSpaces()
                   .EnsureNotNegativeNumber(Messages.NameNegative)
                   .EnsureNotOnlyDigits(Messages.ProductNameOnlyDigits);
    }

    private Category GetCategory(int categoryId)
    {
        categoryId.EnsureValidId();
        return _categoryRepo.GetById(categoryId) ?? throw new NotFoundException(Messages.CategoryNotFound);
    }

    private void CheckNameIsUnique(string name, int currentId)
    {
        bool exists = _productRepo.GetAll()
            .Any(p => p.Name.EqualsIgnoreCase(name) && p.Id != currentId);
        if (exists)
            throw new BusinessRuleException(Messages.ProductNameExists);
    }
}