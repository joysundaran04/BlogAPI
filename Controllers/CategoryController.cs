using BlogWebAPI.Model;
using BlogWebAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace BlogWebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : Controller
    {

        private readonly CategoryService _service;
        private readonly ILogger<CategoryController> _logger;

        public CategoryController(CategoryService service, ILogger<CategoryController> logger)
        {
            _service = service;
                 _logger = logger;
        }

        
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Category>>> GetCategories()
        {
            _logger.LogInformation("Seri Log is Working");
            return Ok(await _service.GetAllCategoriesAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetCategory(int id)
        {
            var category = await _service.GetCategoryByIdAsync(id);
            if (category == null)
                return NotFound(new { message = "Category not found." });

            return Ok(category);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCategory(Category category)
        {
            var created = await _service.CreateCategoryAsync(category);
            return CreatedAtAction(nameof(GetCategory), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCategory(int id, Category category)
        {
            var updated = await _service.UpdateCategoryAsync(id, category);
            if (!updated)
                return NotFound(new { message = "Category not found or ID mismatch." });

            return Ok(new { message = "Category updated successfully!" });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var deleted = await _service.DeleteCategoryAsync(id);
            if (!deleted)
                return NotFound(new { message = "Category not found." });

            return Ok(new { message = "Category deleted successfully!" });
        }
    }
}
