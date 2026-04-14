using System;
using System.Data;
using AutoMapper;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace eCommerce.Infrastructure.DbContext;

public class DapperDbContext
{
    private readonly IConfiguration configuration;
    private readonly IDbConnection dbConnection;

    public DapperDbContext(IConfiguration configuration)
    {
        this.configuration = configuration;
        string connectionString = configuration.GetConnectionString("PostgresConnection")!;
        dbConnection = new NpgsqlConnection(connectionString);
        
        // this.configuration = configuration;
        // string connectionStringTemplate = configuration.GetConnectionString("PostgresConnection")!;

        // string connectionString = connectionStringTemplate.Replace("$POSTGRES_HOST", Environment.GetEnvironmentVariable("POSTGRES_HOST"))
        // .Replace("$POSTGRES_PASSWORD", Environment.GetEnvironmentVariable("POSTGRES_PASSWORD"));

        // dbConnection = new NpgsqlConnection(connectionString);
    }

    public IDbConnection DbConnection => dbConnection;
}

