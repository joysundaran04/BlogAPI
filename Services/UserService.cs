using BlogWebAPI.DTO.USER;
using BlogWebAPI.Model;
using BlogWebAPI.Repositories;

namespace BlogWebAPI.Services
{
    public class UserService
    {
        private readonly IUserRepository _repository;

        public UserService(IUserRepository repository)
        {
            _repository = repository;
        }

        public async Task<string> RegisterAsync(RegisterDTO user)
        {
            var existingUser = await _repository.GetByUsernameAsync(user.username);
            if (existingUser != null)
                return "Username already exists.";

            await _repository.AddUserAsync(user);
            return "User registered successfully!";
        }

        public async Task<object> LoginAsync(string username, string password)
        {
            var user = await _repository.LoginAsync(username, password);
            //return user != null ? user : "Invalid username or password.";
            if (user == null)
                return new { Message = "Invalid username or password" };

            return new
            {
                Message = "Login successful",
                User = user
            };
        }
    }
}
