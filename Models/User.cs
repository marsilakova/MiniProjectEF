using System.ComponentModel.DataAnnotations;

namespace MiniProjectEF.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        // 1:1-relation med användarprofilen
        public UserProfile? Profile { get; set; }

        // 1:N-relation med användarens inlägg
        public List<Post> Posts { get; set; } = new();

        // N:M-relation med grupper
        public List<Group> Groups { get; set; } = new();
        public List<Like> Likes { get; set; } = new();
        public List<Subscription> Following { get; set; } = new();
        public List<Subscription> Followers { get; set; } = new();

    }
}
