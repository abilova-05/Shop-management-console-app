using Domain.Models;

namespace Service.Services;

public interface ICategoryService
{
    Category Create(string name);
    Category Update(int id, string name);
    void Delete(int id);
    Category GetById(int id);
    List<Category> SortByName();
    List<Category> SearchByName(string text);
    List<Category> GetAll();
}
