namespace MovieAppTp3.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

using MovieAppTp3.Models;

public class CustomerController : Controller
{
    private readonly ApplicationdbContext _bd;
    public CustomerController(ApplicationdbContext context)
        {
            _bd = context;
        }
        public IActionResult Index()
        {
            var customers = _bd.Customers.Include(c => c.MembershipType).ToList();
            return View(customers);
        }

        public IActionResult Create()
        {
            // on a recupere la les donner de la table MembershipType
            var members = _bd.MembershipTypes.ToList();
            // on a passer la liste dans le viewBag s mais avant en la changer en format de select avec SelectListItem
            ViewBag.member = members.Select(m => new SelectListItem()
            {
                // on a decoposer les donner pour que la select peut afficher le texte et atribier les id correctement 
                Text = m.Name,
                Value = m.Id.ToString()
            });
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]

        public IActionResult Create( Customer c)
        {
            // on verifier si tout les champs sont respecter :
            // dans le model on a mis [Required] pour indiquer que le champs est  obligatoire dans la base de donner 
            // donc si l'itulisateur laisse le champs vide il va recharger la page 
            if(!ModelState.IsValid)
            {
                var members = _bd.MembershipTypes.ToList();
                ViewBag.member = members.Select(members => new SelectListItem()
                {
                Text = members.Name,
                Value = members.Id.ToString()
                });

                ViewBag.Errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage).ToList();


                return View();
            }

            // c.CustomerId = new Guid(); j'ai pas ajouter ce ligne par ce que j'ai mis que l'id est un int
            // donc il va etre incrimonter automatiquement 

            _bd.Customers.Add(c);
            _bd.SaveChanges();

            return RedirectToAction(nameof(Index));
        }

    
}