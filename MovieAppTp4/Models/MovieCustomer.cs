namespace MovieAppTp4.Models;

public class MovieCustomer
{
    public int CustomerID {get ;set ;}
    public Customer? Customer {get ;set ;}

    public int MovieId {get ;set ;}
    public Movie?  Movie {get ;set ;}
}

