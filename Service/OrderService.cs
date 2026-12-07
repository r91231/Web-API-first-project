using Entities;
using Repositories;
namespace Services
{
    public class OrderService:IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IUserRepository _userRepository;
        private readonly IProductRepository _productRepository;

        public OrderService(IOrderRepository orderRepository, IUserRepository userRepository, IProductRepository productRepository)
        {
            _orderRepository = orderRepository;
            _userRepository = userRepository;
            _productRepository = productRepository;
        }

        public async Task<Order?> AddOrder(Order order)
        {
            if (!await UserExists(order.UserId) || !await AllProductsExist(order))
                return null;

            return await _orderRepository.AddOrder(order);
        }

        public async Task<Order> GetOrder(int id)
        {
            return await _orderRepository.GetOrder(id);
        }

        private async Task<bool> UserExists(int userId)
        {
            return await _userRepository.GetUser(userId) != null;
        }

        private Task<bool> AllProductsExist(Order order)
        {
            return _productRepository.AllProductsExist(order.OrderItems.Select(item => item.ProductId));
        }
    }
}
