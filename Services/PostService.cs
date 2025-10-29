using BlogWebAPI.DTO.POST;
using BlogWebAPI.Model;
using BlogWebAPI.Repositories;

namespace BlogWebAPI.Services
{
    public class PostService
    {
        private readonly IPostRepository _repository;

        public PostService(IPostRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Posts>> GetAllPostsAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<Posts?> GetPostByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Posts> CreatePostAsync(Posts post)
        {
            return await _repository.AddAsync(post);
        }

        public async Task<bool> UpdatePostAsync(int id, Posts post)
        {
            if (id != post.Id) return false;

            var existingPost = await _repository.GetByIdAsync(id);
            if (existingPost == null) return false;

            await _repository.UpdateAsync(post);
            return true;
        }

        public async Task<bool> DeletePostAsync(int id)
        {
            var post = await _repository.GetByIdAsync(id);
            if (post == null) return false;

            await _repository.DeleteAsync(post);
            return true;
        }
    }
}
