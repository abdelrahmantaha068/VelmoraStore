namespace Velmora.Data.Entities
{
    public class AppUser : BaseClass<int>
    {
        public string FullName { get; set; }
        public string Email { get; set; } 
        public string Password { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public List<Order> Orders { get; set; } = [];

    }
}
