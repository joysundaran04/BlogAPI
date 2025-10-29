using BlogWebAPI.DTO.POST;
using BlogWebAPI.Model;

namespace BlogWebAPI.Repositories
{
    public interface IPostRepository
    {
        Task<IEnumerable<Posts>> GetAllAsync();
        Task<Posts?> GetByIdAsync(int id);
        Task<Posts> AddAsync(Posts post);
        Task UpdateAsync(Posts post);
        Task DeleteAsync(Posts post);
    }
}
