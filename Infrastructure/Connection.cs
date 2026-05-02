using System;
using Npgsql;

namespace Infrastructure;

public class DataContext
{
    const string connString = "Server=localhost;Database=exam-4;User Id=postgres;Password=mansur211";
    public NpgsqlConnection GetConnection()
    {
        return new NpgsqlConnection(connString);
    }
}
