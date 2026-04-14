using System;
using AutoMapper;
using eCommerce.Core.DTO;
using eCommerce.Core.Entities;
using eCommerce.Core.Mappers;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Core.ServiceContracts;

namespace eCommerce.Core.Services;

public class UsersService : IUsersService
{
    private readonly IUsersRespiratory usersRespiratory;
    private readonly IMapper mapper;

    public UsersService(IMapper mapper, IUsersRespiratory usersRespiratory)
    {
        this.mapper = mapper;
        this.usersRespiratory = usersRespiratory;
    }
    public async Task<AuthenticationResponse?> Login(LoginRequest loginRequest)
    {
        ApplicationUser? user = await usersRespiratory.GetUserByEmailAndPassword(loginRequest.Email, loginRequest.Password);

        if (user == null)
        {
            return null;
        }

        // return new AuthenticationResponse(user.UserID, user.Email, user.PersonName, user.Gender, "token", Success: true);
        return mapper.Map<AuthenticationResponse>(user) with {Success = true, Token = "token"};
    }

    public async Task<AuthenticationResponse?> Register(RegisterRequest registerRequest)
    {
        ApplicationUser user = mapper.Map<ApplicationUser>(registerRequest);

        ApplicationUser? registeredUser = await usersRespiratory.AddUser(user);
        if (registeredUser == null)
        {
            return null;
        }

        return mapper.Map<AuthenticationResponse>(registeredUser) with { Success = true, Token = "token" };
    }
}
