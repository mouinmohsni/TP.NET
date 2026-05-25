
using MovieAppTp4.Models;
using MovieAppTp4.Repositories.Base;

namespace MovieAppTp4.Repositories.Customers
{
    public interface ICustomerRepository : IGenericRepository <Customer>
    {
         IEnumerable<Customer> GetCustomerWithMembershipType();
    }
}