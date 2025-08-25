using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;

namespace Infrastructure.Repositories
{
    public class SupplierRepository : ISupplierRepository
    {
        private readonly DbConnectionFactory _connectionFactory;
        public SupplierRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<Supplier> GetByIdAsync(int id)
        {
            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                var sql = "SELECT * FROM Suppliers WHERE Id = @Id";
                return await db.QueryFirstOrDefaultAsync<Supplier>(sql, new { Id = id });
            }
        }

        public async Task<IEnumerable<Supplier>> GetAllAsync()
        {
            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                var sql = "SELECT * FROM Suppliers";
                return await db.QueryAsync<Supplier>(sql);
            }
        }

        public async Task AddAsync(Supplier supplier)
        {
            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                var sql = "INSERT INTO Suppliers (Name, ContactEmail, Phone) VALUES (@Name, @ContactEmail, @Phone)";
                await db.ExecuteAsync(sql, supplier);
            }
        }

        public async Task UpdateAsync(Supplier supplier)
        {
            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                var sql = "UPDATE Suppliers SET Name = @Name, ContactEmail = @ContactEmail, Phone = @Phone WHERE Id = @Id";
                await db.ExecuteAsync(sql, supplier);
            }
        }

        public async Task DeleteAsync(int id)
        {
            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                var sql = "DELETE FROM Suppliers WHERE Id = @Id";
                await db.ExecuteAsync(sql, new { Id = id });
            }
        }
    }
}
