using MovieAppTp4.Models;
namespace MovieAppTp4.Service

{
    public interface ICustomerService
    {
        public IEnumerable<Customer> GetCustomerWithMembershipType();

         public IEnumerable<Customer> GetAll();

        public Customer? GetById(object id);

         public void update(Customer customer);

        public void Insert(Customer customer);

        public void Save();

        public void Delete(object id);
    }
}