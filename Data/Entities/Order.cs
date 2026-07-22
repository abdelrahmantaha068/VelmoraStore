using Velmora.Data.ENums;

namespace Velmora.Data.Entities
{
    public class Order : BaseClass<int>
    {
        public int AppUserId { get; set; }
        public AppUser AppUser { get; set; } 
        public DateTime OrderedAt { get; set; } = DateTime.UtcNow;
        public DateTime EstimatedDeliveryDate { get; set; }
        public OrderStatus Status { get; set; }
        public string TrackingNumber { get; set; } 
        public string ShippingFullName { get; set; } 
        public string Phone { get; set; } 
        public string Address { get; set; } 
        public string City { get; set; } 
        public string PostalCode { get; set; } 
        public decimal Total { get; set; }
        public List<OrderItem> Items { get; set; } = [];
    }
}
