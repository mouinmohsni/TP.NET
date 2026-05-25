namespace MovieAppTp2.Models;

public class Movie
{
    public int Id {get ; set;}
    public  string? Name {get ; set;}

    public Guid GenreId { get; set; } // Clé étrangère
    public Genre? Genre { get; set; }  // Propriété de navigation

    public Movie(){
        
    }
}

