using System.ComponentModel.DataAnnotations;

namespace MovieAppTp3.Models;

public class Movie
{
    public int Id {get ; set;}
    [Required]
    public required string Name {get ; set;}
    public DateTime ReleaseDate { get; set; }

    public string? PhotoPath { get; set; }

    [Required]
    public Guid GenreId { get; set; } // Clé étrangère
    public Genre? Genre { get; set; }  // Propriété de navigation

    public ICollection<MovieCustomer>? MovieCustomers { get; set; }

    public Movie(){
        
    }
}

