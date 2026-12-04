

namespace Domain.Models
{
    public sealed class Product : BaseEntity
    {
        public string Name { get; set; }
        public Category CategoryId { get; set; }
    }
}
