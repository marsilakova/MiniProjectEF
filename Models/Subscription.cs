using System.ComponentModel.DataAnnotations;

namespace MiniProjectEF.Models
{
    public class Subscription
    {
        [Key]
        public int Id { get; set; }

        public DateTime SubscribedAt { get; set; } = DateTime.Now;

        // Användaren som följer (prenumeranten)
        public int FollowerId { get; set; }
        public User Follower { get; set; } = null!;

        // Användaren som blir följd
        public int FollowedUserId { get; set; }
        public User FollowedUser { get; set; } = null!;
    }
}
