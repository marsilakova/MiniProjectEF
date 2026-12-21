using System.ComponentModel.DataAnnotations;

namespace MiniProjectEF.Models
{
    public class UserProfile
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(200)]
        public string Bio { get; set; } = string.Empty;

        [MaxLength(50)]
        public string City { get; set; } = string.Empty;

        // Främmande nyckel (Foreign Key) för 1:1-relation
        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }
}
