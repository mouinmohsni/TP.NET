using MovieAppTp5.Models;
using MovieAppTp5.Repositories.Base;
using Microsoft.EntityFrameworkCore;




namespace MovieAppTp5.Repositories.Customers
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