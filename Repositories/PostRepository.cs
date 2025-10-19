using BlogWebAPI.DatabaseContext;
using BlogWebAPI.Model;
using Microsoft.EntityFrameworkCore;

namespace BlogWebAPI.Repositories
{
    public class PostRepository : IPostRepository
    {
        private readonly DataBaseContext _context;

        public PostRepository(DataBaseContext context) {
            _context = context;
        }
        public async Task<Posts> AddAsync(Posts post)
        {
            _context.posts.Add(post);
            await _context.SaveChangesAsync();
            return post;
        }

        public async Task DeleteAsync(Posts post)
        {
            _context.posts.Remove(post);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<Posts>> GetAllAsync()
        {
            return await _context.posts.ToListAsync();
        }

        public async Task<Posts?> GetByIdAsync(int id)
        {
            return await _context.posts.FindAsync(id);
        }

        public async Task UpdateAsync(Posts post)
        {
            _context.Entry(post).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

    }
}
