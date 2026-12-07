

namespace Domain.Models
{
    public sealed class Category : BaseEntity
    {
        public string Name { get; set; }
        public int Capacity { get; set; }
        public List<Product> Products { get; set; } = new List<Product>();
    }
}
