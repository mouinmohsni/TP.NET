
using MovieAppTp4.Repositories.Base;
using MovieAppTp4.Models;

namespace MovieAppTp4.Repositories.MembershipTypes
{
    public class MembershipTypeRepositories: GenericRepository<MembershipType>, IMembershipTypeRepositories
    {
        private readonly ApplicationdbContext _context;

        public MembershipTypeRepositories(ApplicationdbContext context) : base(context)
        {
            _context = context;
        }
    }
}