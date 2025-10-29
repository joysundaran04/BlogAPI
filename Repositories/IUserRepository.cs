using BlogWebAPI.DTO.USER;
using BlogWebAPI.Model;

namespace BlogWebAPI.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByUsernameAsync(string username);

        Task AddUserAsync(RegisterDTO user);

        Task<User?> LoginAsync(string username, string password);
    }
}
