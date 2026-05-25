
using MovieAppTp5.Repositories.Base;
using MovieAppTp5.Models;

namespace MovieAppTp5.Repositories.MembershipTypes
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