namespace Velmora.Data.Entities
{
    public class Category : BaseClass<int>
    {
        public string Name { get; set; }
        public List<Product> Products { get; set; } = [];

    }
}
