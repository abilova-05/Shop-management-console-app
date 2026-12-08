namespace Domain.Models
{
    public class Product : BaseEntity
    {
        public int Count { get; set; }
        public decimal Price { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; }
    }
}