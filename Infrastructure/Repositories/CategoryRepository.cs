using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;

namespace Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly DbConnectionFactory _connectionFactory;
        public CategoryRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<Category> GetByIdAsync(int id)
        {
            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                var sql = "SELECT * FROM Categories WHERE Id = @Id";
                return await db.QueryFirstOrDefaultAsync<Category>(sql, new { Id = id });
            }
        }

        public async Task<IEnumerable<Category>> GetAllAsync()
        {
            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                var sql = "SELECT * FROM Categories";
                return await db.QueryAsync<Category>(sql);
            }
        }

        public async Task AddAsync(Category category)
        {
            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                var sql = "INSERT INTO Categories (Name, Description) VALUES (@Name, @Description)";
                await db.ExecuteAsync(sql, category);
            }
        }

        public async Task UpdateAsync(Category category)
        {
            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                var sql = "UPDATE Categories SET Name = @Name, Description = @Description WHERE Id = @Id";
                await db.ExecuteAsync(sql, category);
            }
        }

        public async Task DeleteAsync(int id)
        {
            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                var sql = "DELETE FROM Categories WHERE Id = @Id";
                await db.ExecuteAsync(sql, new { Id = id });
            }
        }
    }
}
