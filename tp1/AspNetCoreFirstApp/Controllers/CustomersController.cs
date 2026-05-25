using Microsoft.AspNetCore.Mvc;
using AspNetCoreFirstApp.Models ;
using AspNetCoreFirstApp.ViewModels;

namespace AspCoreFirstApp2526.Controllers
{
    public class CustomersController : Controller
    {
        public IActionResult Index()
        {
            Customer client = new Customer{ Id =1 , Name ="mouin"};

        

            var viewModel = new RandomMovieViewModel
                {
                    Customer = client,
                    Movies = Movie.GetMovies()
                };

            return View(viewModel);
        }
    }
}