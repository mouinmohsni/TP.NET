
using MovieAppTp5.Models;
using MovieAppTp5.Repositories.Base;

namespace MovieAppTp5.Repositories.Customers
{
    public interface ICustomerRepository : IGenericRepository <Customer>
    {
         IEnumerable<Customer> GetCustomerWithMembershipType();
    }
}