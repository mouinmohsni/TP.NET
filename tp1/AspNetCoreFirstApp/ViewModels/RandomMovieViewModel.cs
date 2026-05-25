using AspNetCoreFirstApp.Models;

namespace AspNetCoreFirstApp.ViewModels;

public class RandomMovieViewModel
{
    // On met les deux choses dont on a besoin dans notre vue
    public List<Movie>? Movies { get; set; }
    public Customer? Customer { get; set; }
}
