
using MovieAppTp5.Models;

using MovieAppTp5.Repositories.MembershipTypes;

namespace MovieAppTp5.Service
{
    
    public class MembershipTypeService : IMembershipTypeService
    {
        private IMembershipTypeRepositories _membershipTypeRepository ;

        public MembershipTypeService(IMembershipTypeRepositories membershipTypeRepository)
        {
            _membershipTypeRepository = membershipTypeRepository ;
        }

       

         public IEnumerable<MembershipType> GetAll()
        {
            return _membershipTypeRepository.GetAll();
        }

        public MembershipType? GetById(object id)
        {
            return _membershipTypeRepository.GetById(id);
        }

        public void Insert(MembershipType membershipType)
        {
            _membershipTypeRepository.Insert(membershipType);
        }

        public void update(MembershipType membershipType)
        {
            _membershipTypeRepository.Update(membershipType);
        }

        public void Save()
        {
            _membershipTypeRepository.Save();
        }

        public void Delete(object id)
        {
            _membershipTypeRepository.Delete(id);
        }
    }
}