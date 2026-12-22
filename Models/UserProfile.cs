using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MiniProjectEF.Models
{
    public class UserProfile
    {
        [Key]
        public int Id { get; set; }

        [Column("OmMig")] // Byter namn på kolumnen i SQL Server till OmMig
        [MaxLength(200)]
        public string Bio { get; set; } = string.Empty;

        [MaxLength(50)]
        public string City { get; set; } = string.Empty;

        // Främmande nyckel (Foreign Key) för 1:1-relation
        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }
}
