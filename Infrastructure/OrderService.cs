using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using Dapper;
using Domain;

namespace Infrastructure;

public class OrderService
{
    DataContext dataContext = new();
    public async Task AddOrder(Order order)
    {
        using var conn = dataContext.GetConnection();
        conn.Open();

        var query = "insert into orders(customer_id, amount) values(@customer_id, @amount)";
        await conn.ExecuteAsync(query, order);
    }

    public async Task<List<Order>> GetOrders()
    {
        using var conn = dataContext.GetConnection();
        conn.Open();

        var query = "select * from orders";
        var a = await conn.QueryAsync<Order>(query);
        return a.ToList();
    }

    public async Task<Order?> GetOrderById(int id)
    {
        using var conn = dataContext.GetConnection();
        conn.Open();

        var query = "select * from orders where id = @id";
        return await conn.QueryFirstOrDefaultAsync<Order>(query, new {id});
    }

    public async Task DeletOrder(Order order)
    {
        using var conn = dataContext.GetConnection();
        conn.Open();

        var checking = "select * from orders where id = @id";
        var exists = await conn.ExecuteAsync(checking, new {id = order.Id});
        if(exists == 0)
        {
            System.Console.WriteLine("Order not found");
            return;
        }

        var query = "delete from orders where id = @id";
        await conn.ExecuteAsync(query, new {id = order.Id});
    }

    public async Task UpdateOrder(Order order)
    {
        using var conn = dataContext.GetConnection();
        conn.Open();

        var checking = "select * from orders where id = @id";
        var exists = await conn.ExecuteAsync(checking, new {id = order.Id});
        if(exists == 0)
        {
            System.Console.WriteLine("Order is not found");
            return;
        }

        var query = $@"update orders set customer_id = @customerid, amount = @amount where id = @id";
        await conn.ExecuteAsync(query, new {id = order.Id});
   }

    public async Task<List<dynamic>> GetOrdersWithCustom()
    {
        using var conn = dataContext.GetConnection();
        conn.Open();

        var query = $@"select o.id as OrderId, c.fullname as CustomerName, o.amount, o.created_at as CreatedAt
                        from orders o
                        join customers c on c.id = o.customer_id
                        group by o.id, c.fullname";
        var a = await conn.QueryAsync<dynamic>(query);
        return a.ToList();
    }

    public async Task<decimal> GetAllAmount()
    {
        using var conn = dataContext.GetConnection();
        conn.Open();

        var query = "select sum(amount) from orders";
        var a = await conn.QueryFirstOrDefaultAsync<decimal>(query);
        return a;
    }

    public async Task<List<dynamic>> GetCountOfOrders()
    {
        using var conn = dataContext.GetConnection();
        conn.Open();

        var query = $@"select count(o.*), c.fullname from orders o
                        join customers c on c.id = o.customer_id
                        group by c.id";
        var a = await conn.QueryAsync<dynamic>(query);
        return a.ToList();
    }

    public async Task<List<dynamic>> GetTopThreeCustom()
    {
        using var conn = dataContext.GetConnection();
        conn.Open();

        var query = $@"select sum(o.amount), c.fullname from orders o
                        join customers c on c.id = o.customer_id
                        group by c.id
                        order by sum(o.amount) desc
                        limit 3";
        var a = await conn.QueryAsync<dynamic>(query);
        return a.ToList();
    }
}
