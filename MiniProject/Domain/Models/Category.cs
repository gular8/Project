

namespace Domain.Models
{
    public sealed class Category : BaseEntity
    {
        public string Name { get; set; }
        public int Count { get; set; }
        public decimal? Price { get; set; }
        
        public List<Category> Categories { get; set; }
        public int Capacity { get; set; }
    }
}
