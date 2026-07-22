namespace Velmora.Data.Entities
{
    public class PendingUser : BaseClass<int>
    {
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public DateTime ExpiryDate { get; set; }
        public string otp { get; set; }

    }
}
