using AutoMapper;
using Todo.Application.Contracts;
using Todo.Application.Dtos.Request;
using Todo.Domain.DomainEntities;
using Todo.Domain.RepositoryInterface;

namespace Todo.Application.Implementation
{
    public class UserService(
        IUserRepository userRepository, 
        IMapper mapper,
        IPasswordHasher passwordHasher) : IUserService
    {
        public async Task<bool> CreateUserAsync(CreateUserDto userDto)
        {
            var userDomain = mapper.Map<UserDomain>(userDto);
            userDomain.PasswordHash = passwordHasher.Hash(userDomain.PasswordHash);
            userDomain.CreatedBy = "Anonymous registration";

            await userRepository.AddAsync(userDomain);

            var response = await userRepository.CommitAsync();
            return response > 0;
        }
    }
}
