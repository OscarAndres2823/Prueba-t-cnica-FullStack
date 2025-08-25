using Application.Interfaces;
using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Services
{
    public class CategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository;
        }
        public Task<Category> GetByIdAsync(int id) => _categoryRepository.GetByIdAsync(id);
        public Task<IEnumerable<Category>> GetAllAsync() => _categoryRepository.GetAllAsync();
        public Task AddAsync(Category category) => _categoryRepository.AddAsync(category);
        public Task UpdateAsync(Category category) => _categoryRepository.UpdateAsync(category);
        public Task DeleteAsync(int id) => _categoryRepository.DeleteAsync(id);
    }
}
