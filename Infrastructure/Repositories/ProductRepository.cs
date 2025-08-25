using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;

namespace Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly DbConnectionFactory _connectionFactory;
        public ProductRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<Product> GetByIdAsync(int id)
        {
            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                var sql = "SELECT * FROM Products WHERE Id = @Id";
                return await db.QueryFirstOrDefaultAsync<Product>(sql, new { Id = id });
            }
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                var sql = "SELECT * FROM Products";
                return await db.QueryAsync<Product>(sql);
            }
        }

        public async Task AddAsync(Product product)
        {
            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                var sql = "INSERT INTO Products (Name, Description, Price, Stock, CategoryId, SupplierId) VALUES (@Name, @Description, @Price, @Stock, @CategoryId, @SupplierId)";
                await db.ExecuteAsync(sql, product);
            }
        }

        public async Task UpdateAsync(Product product)
        {
            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                var sql = "UPDATE Products SET Name = @Name, Description = @Description, Price = @Price, Stock = @Stock, CategoryId = @CategoryId, SupplierId = @SupplierId WHERE Id = @Id";
                await db.ExecuteAsync(sql, product);
            }
        }

        public async Task DeleteAsync(int id)
        {
            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                var sql = "DELETE FROM Products WHERE Id = @Id";
                await db.ExecuteAsync(sql, new { Id = id });
            }
        }
    }
}
