using System;
using Dapper;
using eCommerce.Core.DTO;
using eCommerce.Core.Entities;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Infrastructure.DbContext;

namespace eCommerce.Infrastructure.Repository;

public class UsersRepository : IUsersRespiratory
{
    private readonly DapperDbContext dbContext;

    public UsersRepository(DapperDbContext dbContext)
    {
        this.dbContext = dbContext;
    }
    public async Task<ApplicationUser?> AddUser(ApplicationUser user)
    {
        user.UserId = Guid.NewGuid();

        // string query = "INSERT INTO public.\"Users\"(\"UserID\", \"Email\", \"PersonName\", \"Gender\", \"Password\") VALUES(@UserId, @Email, @PersonName, @Gender, @Password)";
        string query = @"INSERT INTO public.""Users""
    (""UserId"", ""Email"", ""PersonName"", ""Gender"", ""Password"")
    VALUES (@UserId, @Email, @PersonName, @Gender, @Password)";

        int rowCountedAffected = await dbContext.DbConnection.ExecuteAsync(query, user);

        if (rowCountedAffected > 0)
        {
            return user;
        }
        else
        {
            return null;
        }        
    }

    public async Task<ApplicationUser?> GetUserByEmailAndPassword(string? email, string? password)
    {
        string query = "SELECT * FROM public.\"Users\" WHERE \"Email\" = @Email AND \"Password\" = @Password";
        return await dbContext.DbConnection.QueryFirstOrDefaultAsync<ApplicationUser>(query, new { Email = email, Password = password });
    }
}
