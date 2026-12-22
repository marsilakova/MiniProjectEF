using Microsoft.EntityFrameworkCore;
using MiniProjectEF.Models;

namespace MiniProjectEF
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Like> Likes { get; set; }
        public DbSet<Subscription> Subscriptions { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                "Server=USERORG-O08F0UP;Database=Lexicon1;Trusted_Connection=True;TrustServerCertificate=True;"
            );
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1. 1:1-relation (User <-> UserProfile)
            modelBuilder.Entity<User>()
                .HasOne(u => u.Profile)
                .WithOne(p => p.User)
                .HasForeignKey<UserProfile>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // 2. 1:N-relation (User <-> Post)
            modelBuilder.Entity<Post>()
                .HasOne(p => p.User)
                .WithMany(u => u.Posts)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // 3. N:M-relation (User <-> Group)
            modelBuilder.Entity<User>()
                .HasMany(u => u.Groups)
                .WithMany(g => g.Users)
                .UsingEntity(j => j.ToTable("UserGroups"));

            // 4. Likes (User <-> Post)
            modelBuilder.Entity<Like>()
                .HasOne(l => l.User)
                .WithMany(u => u.Likes)
                .HasForeignKey(l => l.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Like>()
                .HasOne(l => l.Post)
                .WithMany(p => p.Likes)
                .HasForeignKey(l => l.PostId)
                .OnDelete(DeleteBehavior.Cascade);

            // 5. Subscriptions (Prenumerationer mellan användare)
            modelBuilder.Entity<Subscription>()
                .HasOne(s => s.Follower)
                .WithMany(u => u.Following)
                .HasForeignKey(s => s.FollowerId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Subscription>()
                .HasOne(s => s.FollowedUser)
                .WithMany(u => u.Followers)
                .HasForeignKey(s => s.FollowedUserId)
                .OnDelete(DeleteBehavior.NoAction);

            // 6. Data Seeding (startdata)
            modelBuilder.Entity<User>().HasData(
                new User { Id = 1, Username = "anna_dev", Email = "anna@example.se" },
                new User { Id = 2, Username = "erik_se", Email = "erik@example.se" }
            );

            modelBuilder.Entity<UserProfile>().HasData(
                new UserProfile { Id = 1, UserId = 1, Bio = "C#- och EF Core-utvecklare", City = "Malmö" },
                new UserProfile { Id = 2, UserId = 2, Bio = "Systemutvecklarstudent på Lexicon", City = "Stockholm" }
            );

            modelBuilder.Entity<Post>().HasData(
                new Post { Id = 1, UserId = 1, Title = "Hej EF Core!", Content = "Mitt första databasprojekt med Entity Framework.", CreatedAt = new DateTime(2026, 12, 21) },
                new Post { Id = 2, UserId = 2, Title = "Lär mig SQL", Content = "Migreringar gör utvecklingen mycket enklare.", CreatedAt = new DateTime(2026, 12, 21) }
            );

            modelBuilder.Entity<Group>().HasData(
                new Group { Id = 1, Name = "C#-utvecklare", Description = "Gemenskap för .NET-programmerare" },
                new Group { Id = 2, Name = "Lexicon Studenter", Description = "Studiegrupp för databasprojekt" }
            );

            modelBuilder.Entity<Like>().HasData(
                new Like { Id = 1, UserId = 2, PostId = 1, CreatedAt = new DateTime(2026, 12, 22) }
            );

            modelBuilder.Entity<Subscription>().HasData(
                new Subscription { Id = 1, FollowerId = 2, FollowedUserId = 1, SubscribedAt = new DateTime(2026, 12, 22) }
            );
        }
    }
}
