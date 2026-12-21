using Microsoft.EntityFrameworkCore;
using MiniProjectEF.Models;
using System.Reflection.Emit;

namespace MiniProjectEF
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<Post> Posts { get; set; }
        public DbSet<Group> Groups { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Anslutningssträng till SQL Server och databasen Lexicon1
            optionsBuilder.UseSqlServer(
                "Server=USERORG-O08F0UP;Database=Lexicon1;Trusted_Connection=True;TrustServerCertificate=True;"
            );
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1. Konfigurera 1:1-relation (User <-> UserProfile) med Fluent API
            modelBuilder.Entity<User>()
                .HasOne(u => u.Profile)
                .WithOne(p => p.User)
                .HasForeignKey<UserProfile>(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // 2. Konfigurera 1:N-relation (User <-> Post) med Fluent API
            modelBuilder.Entity<Post>()
                .HasOne(p => p.User)
                .WithMany(u => u.Posts)
                .HasForeignKey(p => p.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // 3. Konfigurera N:M-relation (User <-> Group) med kopplingstabellen UserGroups
            modelBuilder.Entity<User>()
                .HasMany(u => u.Groups)
                .WithMany(g => g.Users)
                .UsingEntity(j => j.ToTable("UserGroups"));

            // 4. Data Seeding (startdata i databasen)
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
        }
    }
}
