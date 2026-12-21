using System.ComponentModel.DataAnnotations;

namespace MiniProjectEF.Models
{
    public class Group
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(80)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(200)]
        public string Description { get; set; } = string.Empty;

        // N:M-relation med användare
        public List<User> Users { get; set; } = new();
    }
}
