using System;
using System.Runtime.InteropServices;
using Dapper;
using Domain;

namespace Infrastructure;

public class CustomerService
{
    DataContext dataContext = new();
    public async Task AddCustomer(Customer customer)
    {
        using var conn = dataContext.GetConnection();
        conn.Open();

        if (string.IsNullOrWhiteSpace(customer.FullName))
        {
            System.Console.WriteLine("Customer name is requared");
            return;
        }

        var query = "insert into customers(fullname) values(@fullname)";
        await conn.ExecuteAsync(query, customer);
    }

    public async Task<List<Customer>> GetCustomers()
    {
        using var conn = dataContext.GetConnection();
        conn.Open();

        var query = "select * from customers";
        var a = await conn.QueryAsync<Customer>(query);
        return a.ToList();
    }

    public async Task<Customer?> GetCustomerById(int id)
    {
        using var conn = dataContext.GetConnection();
        conn.Open();

        var checking = "select * from customers where id = @id";
        var exists = await conn.ExecuteAsync(checking, new {id});
        if(exists == 0)
        {
            return null;
        }

        var query = "select * from customers where id = @id";
        return await conn.QueryFirstOrDefaultAsync<Customer>(query, new {id});
    }

    public async Task DeletCustomer(Customer customer)
    {
        using var conn = dataContext.GetConnection();
        conn.Open();

        var checking = "select * from customers where id = @id";
        var exists = await conn.ExecuteAsync(checking, new {id = customer.Id});
        if(exists == 0)
        {
            System.Console.WriteLine("Customer not found");
            return;
        }

        var query = "delete from customers where id = @id";
        await conn.ExecuteAsync(query, new {id = customer.Id});
    }

    public async Task UpdateCustomer(Customer customer)
    {
        using var conn = dataContext.GetConnection();
        conn.Open();

        if (string.IsNullOrWhiteSpace(customer.FullName))
        {
            System.Console.WriteLine("Full name is requared");
            return;
        }

        var checking = "select * from customers where id = @id";
        var exists = await conn.ExecuteAsync(checking, new {id = customer.Id});
        if(exists == 0)
        {
            System.Console.WriteLine("Customer is not found");
            return;
        }

        var query = $@"update customers set fullname = @fullname where id = @id";
        await conn.ExecuteAsync(query, new {id = customer.Id});

   }
}
