using Velmora.Data.Context;
using Velmora.ViewModels;

namespace Velmora.Service
{

    public interface IOrderService
    {
        public Task<OrderViewModel> GetOrdersAsync(string userId);

    }
    public class OrderService : IOrderService
    {
        private readonly VelomraContext _context;

        public OrderService(VelomraContext context)
        {
            _context = context;
        }

        public Task<OrderViewModel> GetOrdersAsync(string userId)
        {
            throw new NotImplementedException();
        }
    }
}
