
namespace Domain.Models
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }

        public string Name { get; set; }=string.Empty;
        public DateTime CreatedDate { get; set; } = DateTime.Now;

    }
}
