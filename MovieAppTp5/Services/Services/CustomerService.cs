
using MovieAppTp5.Models;

using MovieAppTp5.Repositories.Customers;

namespace MovieAppTp5.Service
{
    
    public class CustomerService : ICustomerService
    {
        private ICustomerRepository _customerRepository ;

        public CustomerService(ICustomerRepository customerRepository)
        {
            _customerRepository = customerRepository ;
        }

        public IEnumerable<Customer> GetCustomerWithMembershipType()
        {
            return _customerRepository.GetCustomerWithMembershipType();
        }

         public IEnumerable<Customer> GetAll()
        {
            return _customerRepository.GetAll();
        }

        public Customer? GetById(object id)
        {
            return _customerRepository.GetById(id);
        }

         public void update(Customer customer)
        {
            _customerRepository.Update(customer);
        }

        public void Insert(Customer customer)
        {
            _customerRepository.Insert(customer);
        }

        public void Save()
        {
            _customerRepository.Save();
        }

        public void Delete(object id)
        {
            _customerRepository.Delete(id);
        }
    }
}