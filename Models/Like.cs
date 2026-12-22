using System.ComponentModel.DataAnnotations;

namespace MiniProjectEF.Models
{
    public class Like
    {
        [Key]
        public int Id { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        // Användaren som gillar inlägget
        public int UserId { get; set; }
        public User User { get; set; } = null!;

        // Inlägget som har gillats
        public int PostId { get; set; }
        public Post Post { get; set; } = null!;
    }
}
