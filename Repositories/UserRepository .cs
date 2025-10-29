using BlogWebAPI.DatabaseContext;
using BlogWebAPI.DTO.USER;
using BlogWebAPI.Model;
using Microsoft.EntityFrameworkCore;
using System;

namespace BlogWebAPI.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly DataBaseContext _context;

        public UserRepository(DataBaseContext context)
        {
            _context = context;
        }
        public async Task AddUserAsync(RegisterDTO userDto)
        {
            //_context.users.Add(user);
            //await _context.SaveChangesAsync();

            // 1️⃣ Check if user already exists
            if (_context.users.Any(u => u.email == userDto.email))
                throw new Exception("User already exists");

            // 2️⃣ Hash password before saving
            //string hashedPassword = BCrypt.Net.BCrypt.HashPassword(userDto.password);
            // ✅ Map DTO → Entity
            var user = new User
            {
                username = userDto.username,
                email = userDto.email,
                password = userDto.password,
            };

            await _context.users.AddAsync(user);
            await _context.SaveChangesAsync();
        }
        public async Task<User?> GetByUsernameAsync(string username)
        {
            return await _context.users.FirstOrDefaultAsync(u => u.username == username);
        }

        public async Task<User?> LoginAsync(string username, string password)
        {
            return await _context.users
                .FirstOrDefaultAsync(u => u.username == username && u.password == password);
            // 1️⃣ Find user by email or username
            //var user = await _context.users
            //    .FirstOrDefaultAsync(u => u.username == username );

            //if (user == null)
            //    throw new Exception("User not found");

            //// 2️⃣ Verify password
            //bool isValid = BCrypt.Net.BCrypt.Verify(password, user.password);

            //if (!isValid)
            //    throw new Exception("Invalid password");

            //// 3️⃣ (Optional) Generate JWT token here
            //return user;
        }
    }
}
