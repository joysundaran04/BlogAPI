using System.ComponentModel.DataAnnotations.Schema;

namespace BlogWebAPI.Model
{
    public class Posts
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool Published { get; set; } = false;


        // Foreign Key
        public int CategoryId { get; set; }

        [NotMapped] // EF Core ignores this
        public string? CategoryName { get; set; }

    }
    }
