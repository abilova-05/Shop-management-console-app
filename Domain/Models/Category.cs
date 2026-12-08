namespace Domain.Models
{
    public class Category : BaseEntity
    {
        public string Name { get; set; } // Əgər BaseEntity-də varsa, bu sətri silə bilərsən
        public List<Product> Products { get; set; } = new List<Product>();
    }
}