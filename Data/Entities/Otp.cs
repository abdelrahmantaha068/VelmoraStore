namespace Velmora.Data.Entities
{
    public class Otp : BaseClass<int>
    {
        public string Email { get; set; }
        public string Code { get; set; }
        public DateTime ExpiryDate { get; set; }
    }
}
