

namespace Domain.Models
{
    internal sealed class Category : BaseEntity
    {
        public string Name { get; set; }
        public int Count { get; set; }
        public decimal? Price { get; set; }
        
        public List<Category> Categories { get; set; }

    }
}
