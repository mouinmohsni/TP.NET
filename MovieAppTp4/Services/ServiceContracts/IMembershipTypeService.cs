using MovieAppTp4.Models;
namespace MovieAppTp4.Service

{
    public interface IMembershipTypeService
    {

         public IEnumerable<MembershipType> GetAll();

        public MembershipType? GetById(object id);

        public void Insert(MembershipType membershipType);

        public void update(MembershipType membershipType);


        public void Save();

        public void Delete(object id);
    }
}