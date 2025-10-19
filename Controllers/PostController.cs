using BlogWebAPI.DatabaseContext;
using BlogWebAPI.Model;
using BlogWebAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BlogWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PostController : Controller
    {
        private readonly PostService _service;

        public PostController(PostService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetPosts()
        {
            var posts = await _service.GetAllPostsAsync();
            return Ok(posts);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetPost(int id)
        {
            var post = await _service.GetPostByIdAsync(id);
            if (post == null)
                return NotFound(new { message = "Post not found." });

            return Ok(post);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePost(Posts post)
        {
            var created = await _service.CreatePostAsync(post);
            return CreatedAtAction(nameof(GetPost), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePost(int id, Posts post)
        {
            var updated = await _service.UpdatePostAsync(id, post);
            if (!updated)
                return NotFound(new { message = "Post not found or ID mismatch." });

            return Ok(new { message = "Post updated successfully!" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePost(int id)
        {
            var deleted = await _service.DeletePostAsync(id);
            if (!deleted)
                return NotFound(new { message = "Post not found." });

            return Ok(new { message = "Post deleted successfully!" });
        }


    }
}
