using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace MovieAppTp5.Models;
public class ApplicationdbContext : IdentityDbContext<IdentityUser>
{
    public ApplicationdbContext(DbContextOptions options):base(options)
        {
        } 

    public DbSet<Movie> Movies { get; set; }
    public DbSet<Genre> Genres { get; set; }
    public DbSet<Customer> Customers { get; set; }

    public DbSet<MembershipType> MembershipTypes { get; set;}

    public DbSet<MovieCustomer> MovieCustomer { get; set;}


     protected override void OnModelCreating(ModelBuilder modelBuilder)
    {

    // --- MÉTHODE TP2 : Seed en dur ---
    base.OnModelCreating(modelBuilder);


    // preparer des id pour les genre 
    Guid actionId = Guid.Parse("84ca0bcd-082c-49cb-aa77-ea2f1f5f8286");
    Guid sciFiId = Guid.Parse("79e6f638-d7e7-4f63-8365-f172cb925382");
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

    // 3. Seed des MembershipType
    modelBuilder.Entity<MembershipType>().HasData(
        new MembershipType { Id = 1, Name = "Gratuit", SignUpFee = 0, DurationInMonth = 0, DiscountRate = 0 },
        new MembershipType { Id = 2, Name = "Mensuel", SignUpFee = 10, DurationInMonth = 1, DiscountRate = 10 },
        new MembershipType { Id = 3, Name = "Trimestriel", SignUpFee = 25, DurationInMonth = 3, DiscountRate = 15 },
        new MembershipType { Id = 4, Name = "Annuel", SignUpFee = 80, DurationInMonth = 12, DiscountRate = 20 }
    );
    // 4. seed des client
    modelBuilder.Entity<Customer>().HasData(
    new Customer { Id = 1, Name = "Mouin", MembershipTypeId = 4 },
    new Customer { Id = 2, Name = "Jean Dupont", MembershipTypeId = 1 }
    );

    // 5. definier que les deux id sont le cle primere du table 
     modelBuilder.Entity<MovieCustomer>()
        .HasKey(mc => new { mc.CustomerID, mc.MovieId });

    // --- MÉTHODE TP3 : Seed via JSON ---
        base.OnModelCreating(modelBuilder);
        string GenreJSon = System.IO.File.ReadAllText("Genre.Json");
        List<Genre>? genres = System.Text.Json.
        JsonSerializer.Deserialize<List<Genre>>(GenreJSon);
        //Seed to categorie
        foreach (Genre c in genres)
        modelBuilder.Entity<Genre>()
        .HasData(c);
    }

   

}