using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Data;

namespace Infrastructure.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly DbConnectionFactory _connectionFactory;
        public OrderRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<Order> GetByIdAsync(int id)
        {
            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                var sql = "SELECT * FROM Orders WHERE Id = @Id";
                var order = await db.QueryFirstOrDefaultAsync<Order>(sql, new { Id = id });
                if (order != null)
                {
                    var itemsSql = "SELECT * FROM OrderItems WHERE OrderId = @OrderId";
                    var items = await db.QueryAsync<OrderItem>(itemsSql, new { OrderId = id });
                    order.Items = items.AsList();
                }
                return order;
            }
        }

        public async Task<IEnumerable<Order>> GetAllAsync()
        {
            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                var sql = "SELECT * FROM Orders";
                var orders = await db.QueryAsync<Order>(sql);
                foreach (var order in orders)
                {
                    var itemsSql = "SELECT * FROM OrderItems WHERE OrderId = @OrderId";
                    var items = await db.QueryAsync<OrderItem>(itemsSql, new { OrderId = order.Id });
                    order.Items = items.AsList();
                }
                return orders;
            }
        }

        public async Task AddAsync(Order order)
        {
            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                var sql = "INSERT INTO Orders (OrderDate, UserId) VALUES (@OrderDate, @UserId) RETURNING Id";
                var orderId = await db.ExecuteScalarAsync<int>(sql, order);
                foreach (var item in order.Items)
                {
                    var itemSql = "INSERT INTO OrderItems (OrderId, ProductId, Quantity, UnitPrice) VALUES (@OrderId, @ProductId, @Quantity, @UnitPrice)";
                    await db.ExecuteAsync(itemSql, new { OrderId = orderId, item.ProductId, item.Quantity, item.UnitPrice });
                }
            }
        }

        public async Task UpdateAsync(Order order)
        {
            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                var sql = "UPDATE Orders SET OrderDate = @OrderDate, UserId = @UserId WHERE Id = @Id";
                await db.ExecuteAsync(sql, order);
                // Actualizar items si es necesario
            }
        }

        public async Task DeleteAsync(int id)
        {
            using (IDbConnection db = _connectionFactory.CreateConnection())
            {
                var itemsSql = "DELETE FROM OrderItems WHERE OrderId = @OrderId";
                await db.ExecuteAsync(itemsSql, new { OrderId = id });
                var sql = "DELETE FROM Orders WHERE Id = @Id";
                await db.ExecuteAsync(sql, new { Id = id });
            }
        }
    }
}
