using Microsoft.EntityFrameworkCore;

namespace MovieAppTp2.Models;
public class ApplicationdbContext : DbContext
{
    public ApplicationdbContext(DbContextOptions options):base(options)
        {
        } 

    public DbSet<Movie> Movies { get; set; }
    public DbSet<Genre> Genres { get; set; }
    public DbSet<Customer> Customers { get; set; }

     protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

         Guid actionId = Guid.Parse("84ca0bcd-082c-49cb-aa77-ea2f1f5f8285");
    Guid sciFiId = Guid.Parse("79e6f638-d7e7-4f63-8365-f172cb925381");
    Guid dramaId = Guid.Parse("55d5e532-a22d-4d5c-8899-f112cb925444");
    Guid animationId = Guid.Parse("22c2d211-b11c-4c4b-7788-e112cb925333");

    // 2. Seed des Genres
    modelBuilder.Entity<Genre>().HasData(
        new Genre { Id = actionId, Name = "Action" },
        new Genre { Id = sciFiId, Name = "Science Fiction" },
        new Genre { Id = dramaId, Name = "Drame" },
        new Genre { Id = animationId, Name = "Animation" }
    );

    // 3. Seed des Movies (8 films uniques liés à leurs genres)
    modelBuilder.Entity<Movie>().HasData(
        new Movie { Id = 1, Name = "Gladiator", GenreId = actionId },
        new Movie { Id = 2, Name = "Inception", GenreId = sciFiId },
        new Movie { Id = 3, Name = "The Godfather", GenreId = dramaId },
        new Movie { Id = 4, Name = "Toy Story", GenreId = animationId },
        new Movie { Id = 5, Name = "The Dark Knight", GenreId = actionId },
        new Movie { Id = 6, Name = "Interstellar", GenreId = sciFiId },
        new Movie { Id = 7, Name = "Parasite", GenreId = dramaId },
        new Movie { Id = 8, Name = "Spider-Man: Into the Spider-Verse", GenreId = animationId }
    );
    }
}