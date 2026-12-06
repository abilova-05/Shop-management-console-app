
namespace Domain.Models
{
    public class Category:BaseEntity
    {
        public List<Product> Products { get; set; };
    }
}
