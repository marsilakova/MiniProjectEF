using System.ComponentModel.DataAnnotations;

namespace MiniProjectEF.Models
{
    public class Post
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Främmande nyckel (Foreign Key) för 1:N-relation
        public int UserId { get; set; }
        public User User { get; set; } = null!;
        public List<Like> Likes { get; set; } = new();

    }
}
