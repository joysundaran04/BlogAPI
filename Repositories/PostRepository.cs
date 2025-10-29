using BlogWebAPI.DatabaseContext;
using BlogWebAPI.DTO.POST;
using BlogWebAPI.Model;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;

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
            //var post1 = new Post
            //{
            //    Title = post.Title,
            //    Content = post.Content,
            //    CategoryId = post.CategoryId
            //};

            //_context.posts.Add(post1);
            //await _context.SaveChangesAsync();

            //var response = new PostResponseDto
            //{
            //    Id = post1.Id,
            //    Title = post1.Title,
            //    Content = post1.Content,
            //    CategoryId = post1.CategoryId,
            
            //};

            //return Ok(response);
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
            //return await _context.posts.FindAsync(id);
            var post = await _context.posts
           .FirstOrDefaultAsync(p => p.Id == id);

            if (post != null)
            {
                post.CategoryName = await _context.Category
                    .Where(c => c.Id == post.CategoryId)
                    .Select(c => c.Name)
                    .FirstOrDefaultAsync();
            }

            return post;
        }

        public async Task UpdateAsync(Posts post)
        {
            _context.Entry(post).State = EntityState.Modified;
            await _context.SaveChangesAsync();
        }

    }
}
