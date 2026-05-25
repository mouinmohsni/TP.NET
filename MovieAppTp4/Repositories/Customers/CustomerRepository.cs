using MovieAppTp4.Models;
using MovieAppTp4.Repositories.Base;
using Microsoft.EntityFrameworkCore;




namespace MovieAppTp4.Repositories.Customers
{
    public class CustomerRepository : GenericRepository<Customer>, ICustomerRepository
    {
     private readonly ApplicationdbContext _context;
     
     
     public CustomerRepository(ApplicationdbContext context) : base(context)
        {
            _context = context;
        }

         public IEnumerable<Customer> GetCustomerWithMembershipType()
        {
            return _context.Customers.Include(m => m.MembershipType).ToList();
        }
        
           
    }
    
}