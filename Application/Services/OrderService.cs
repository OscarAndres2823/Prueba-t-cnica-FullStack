using Application.Interfaces;
using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Services
{
    public class OrderService
    {
        private readonly IOrderRepository _orderRepository;
        public OrderService(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }
        public Task<Order> GetByIdAsync(int id) => _orderRepository.GetByIdAsync(id);
        public Task<IEnumerable<Order>> GetAllAsync() => _orderRepository.GetAllAsync();
        public Task AddAsync(Order order) => _orderRepository.AddAsync(order);
        public Task UpdateAsync(Order order) => _orderRepository.UpdateAsync(order);
        public Task DeleteAsync(int id) => _orderRepository.DeleteAsync(id);
    }
}
