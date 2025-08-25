using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;

namespace Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly DbConnectionFactory _connectionFactory;
        public UserRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<User> GetByIdAsync(int id)
        {
            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                var sql = "SELECT * FROM Users WHERE Id = @Id";
                return await db.QueryFirstOrDefaultAsync<User>(sql, new { Id = id });
            }
        }

        public async Task<User> GetByUsernameAsync(string username)
        {
            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                var sql = "SELECT * FROM Users WHERE Username = @Username";
                return await db.QueryFirstOrDefaultAsync<User>(sql, new { Username = username });
            }
        }

        public async Task<IEnumerable<User>> GetAllAsync()
        {
            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                var sql = "SELECT * FROM Users";
                return await db.QueryAsync<User>(sql);
            }
        }

        public async Task AddAsync(User user)
        {
            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                var sql = "INSERT INTO Users (Username, PasswordHash, Email, IsActive) VALUES (@Username, @PasswordHash, @Email, @IsActive)";
                await db.ExecuteAsync(sql, user);
            }
        }

        public async Task UpdateAsync(User user)
        {
            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                var sql = "UPDATE Users SET Username = @Username, PasswordHash = @PasswordHash, Email = @Email, IsActive = @IsActive WHERE Id = @Id";
                await db.ExecuteAsync(sql, user);
            }
        }

        public async Task DeleteAsync(int id)
        {
            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                var sql = "DELETE FROM Users WHERE Id = @Id";
                await db.ExecuteAsync(sql, new { Id = id });
            }
        }
    }
}
