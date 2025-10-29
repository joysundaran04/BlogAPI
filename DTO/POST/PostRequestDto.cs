using System.ComponentModel.DataAnnotations.Schema;

namespace BlogWebAPI.DTO.POST
{
    public class PostRequestDto
    {
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool Published { get; set; } = false;


        // Foreign Key
        public int CategoryId { get; set; }
    }
}
