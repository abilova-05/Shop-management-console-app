using Domain.Models;
using Repository.Repositories.IRepositories;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Helpers.Extensions;


namespace Service.Services;


public class CategoryService : ICategoryService
{
    private readonly IBaseRepository<Category> _categoryRepo;
    private readonly IBaseRepository<Product> _productRepo;

    public CategoryService(IBaseRepository<Category> categoryRepo, IBaseRepository<Product> productRepo)
    {
        _categoryRepo = categoryRepo;
        _productRepo = productRepo;
    }
    public Category Create(string name)
    {
        string newName = name.EnsureValidName()
                             .EnsureNotNegativeNumber(Messages.NameNegative)
                             .EnsureNotOnlyDigits(Messages.CategoryNameOnlyDigits);
        var category = new Category { Name = newName };
        _categoryRepo.Create(category);
        return category;
    }

    public Category Update(int id, string name)
    {
        var category = GetById(id);
        string newName = name.EnsureValidName()
                             .EnsureNotNegativeNumber(Messages.NameNegative)
                             .EnsureNotOnlyDigits(Messages.CategoryNameOnlyDigits);
        category.Name = newName;
        _categoryRepo.Update(category);
        return category;
    }

    public void Delete(int id)
    {
        var category = GetById(id);
        bool hasProducts = _productRepo.GetAll().Any(p => p.Category.Id == id);
        if (hasProducts)
            throw new BusinessRuleException(Messages.CategoryHasProducts);
        _categoryRepo.Delete(category);
    }

    public Category GetById(int id)
    {
        id.EnsureValidId();
        return _categoryRepo.GetById(id) ?? throw new NotFoundException(Messages.CategoryNotFound);
    }

    public List<Category> SortByName()
    {
        return _categoryRepo.GetAll()
            .OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public List<Category> SearchByName(string text)
    {
        string search = text.EnsureNotEmpty(Messages.SearchTextEmpty);
        return _categoryRepo.GetAll()
            .Where(c => c.Name.ContainsIgnoreCase(search))
            .ToList();
    }

    public List<Category> GetAll()
    {
        return _categoryRepo.GetAll();
    }
    private void CheckNameIsUnique(string name, int currentId)
    {
        bool exists = _categoryRepo.GetAll()
            .Any(c => c.Name.EqualsIgnoreCase(name) && c.Id != currentId);
        if (exists)
            throw new BusinessRuleException(Messages.CategoryNameExists);
    }

}
