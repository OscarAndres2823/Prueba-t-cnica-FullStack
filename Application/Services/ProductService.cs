using Application.Interfaces;
using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Services
{
    public class ProductService
    {
        private readonly IProductRepository _productRepository;
        public ProductService(IProductRepository productRepository)
        {
            _productRepository = productRepository;
        }
        public Task<Product> GetByIdAsync(int id) => _productRepository.GetByIdAsync(id);
        public Task<IEnumerable<Product>> GetAllAsync() => _productRepository.GetAllAsync();
        public Task AddAsync(Product product) => _productRepository.AddAsync(product);
        public Task UpdateAsync(Product product) => _productRepository.UpdateAsync(product);
        public Task DeleteAsync(int id) => _productRepository.DeleteAsync(id);
    }
}
