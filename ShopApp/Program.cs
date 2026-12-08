using System.Text;
using Controllers;
using Domain.Models;
using Repository.Repositories;
using Service.Services;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

var categoryRepo = new BaseRepository<Category>();
var productRepo = new BaseRepository<Product>();

var categoryService = new CategoryService(categoryRepo, productRepo);
var productService = new ProductService(productRepo, categoryRepo);

var controller = new ShopController(categoryService, productService);
controller.Run();
