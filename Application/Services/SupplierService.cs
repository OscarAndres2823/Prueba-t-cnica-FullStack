using Application.Interfaces;
using Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Services
{
    public class SupplierService
    {
        private readonly ISupplierRepository _supplierRepository;
        public SupplierService(ISupplierRepository supplierRepository)
        {
            _supplierRepository = supplierRepository;
        }
        public Task<Supplier> GetByIdAsync(int id) => _supplierRepository.GetByIdAsync(id);
        public Task<IEnumerable<Supplier>> GetAllAsync() => _supplierRepository.GetAllAsync();
        public Task AddAsync(Supplier supplier) => _supplierRepository.AddAsync(supplier);
        public Task UpdateAsync(Supplier supplier) => _supplierRepository.UpdateAsync(supplier);
        public Task DeleteAsync(int id) => _supplierRepository.DeleteAsync(id);
    }
}
