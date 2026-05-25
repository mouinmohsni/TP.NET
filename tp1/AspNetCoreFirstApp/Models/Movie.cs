namespace AspNetCoreFirstApp.Models;

public class Movie
{
    public int Id { get; set; }
    public string? Name { get; set; }


     public static List<Movie> GetMovies()
    {
        return new List<Movie>
        {
            new Movie { Id = 1, Name = "Inception" },
            new Movie { Id = 2, Name = "Interstellar" },
            new Movie { Id = 3, Name = "The Matrix" }
        };
    }
}
