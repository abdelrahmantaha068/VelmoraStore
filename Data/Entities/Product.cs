namespace Velmora.Data.Entities
{
    public class Product : BaseClass<int>
    {

        public string Name { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public bool InStock { get; set; }
        public string? ImageUrl { get; set; }
        public int CategoryId { get; set; }
        public Category category { get; set; } = null!;
    }
}
