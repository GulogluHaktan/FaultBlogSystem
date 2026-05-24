using FaultBlogSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace FaultBlogSystem.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<CarPart> CarParts => Set<CarPart>();
    public DbSet<FaultReport> FaultReports => Set<FaultReport>();
    public DbSet<Blog> Blogs => Set<Blog>();
    public DbSet<BlogResponse> BlogResponses => Set<BlogResponse>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .Property(user => user.Email)
            .UseCollation("NOCASE");
        modelBuilder.Entity<User>()
            .Property(user => user.UserName)
            .UseCollation("NOCASE");
        modelBuilder.Entity<User>()
            .HasIndex(user => user.Email)
            .IsUnique();
        modelBuilder.Entity<User>()
            .HasIndex(user => user.UserName)
            .IsUnique();

        modelBuilder.Entity<CarPart>()
            .HasIndex(part => part.PartName)
            .IsUnique();

        modelBuilder.Entity<FaultReport>()
            .HasOne(report => report.CreatedByUser)
            .WithMany(user => user.FaultReports)
            .HasForeignKey(report => report.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Blog>()
            .HasOne(blog => blog.CreatedByUser)
            .WithMany(user => user.Blogs)
            .HasForeignKey(blog => blog.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BlogResponse>()
            .HasOne(response => response.User)
            .WithMany(user => user.BlogResponses)
            .HasForeignKey(response => response.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BlogResponse>()
            .HasOne(response => response.Blog)
            .WithMany(blog => blog.BlogResponses)
            .HasForeignKey(response => response.BlogId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Notification>()
            .HasOne(notification => notification.User)
            .WithMany(user => user.Notifications)
            .HasForeignKey(notification => notification.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<CarPart>().HasData(
            new CarPart { Id = 1, PartName = "Motor" },
            new CarPart { Id = 2, PartName = "Fren" },
            new CarPart { Id = 3, PartName = "Balata" },
            new CarPart { Id = 4, PartName = "Akü" },
            new CarPart { Id = 5, PartName = "Şanzıman" },
            new CarPart { Id = 6, PartName = "Radyatör" },
            new CarPart { Id = 7, PartName = "Far" },
            new CarPart { Id = 8, PartName = "Lastik" },
            new CarPart { Id = 9, PartName = "Klima" },
            new CarPart { Id = 10, PartName = "Egzoz" });
    }
}
