using Domain.Models;

namespace Service.Services;

public interface IProductService
{
    Product Create(string name, int count, decimal price, int categoryId);
    Product Update(int id, string name, int count, decimal price, int categoryId);
    void Delete(int id);
    Product GetById(int id);
    List<Product> SearchByName(string text);
    List<Product> FilterByCategoryName(string categoryName);
    List<Product> SortByPrice();
    List<Product> GetAll();
}
