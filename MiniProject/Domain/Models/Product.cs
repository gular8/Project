

namespace Domain.Models
{
    public sealed class Product : BaseEntity
    {
        public string Name { get; set; }
        public Category CategoryId { get; set; }
        public int Count { get; set; }
        public decimal Price { get; set; }
        public Category Category { get; set; }
    }
}
