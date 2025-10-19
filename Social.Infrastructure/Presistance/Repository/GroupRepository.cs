using Social.Application.DTO;
using Social.Domain.Entity;
using Social.Domain.Interface;
using Social.Infrastructure.Presistance.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Infrastructure.Presistance.Repository
{
    public class GroupRepository : Repository<Group>, IGroupRepository
    {
        public GroupRepository(ApplicationDBContext _context) 
            : base(_context)
        {
        }

        public async Task<string> ActiveOrDeActiveGroups(int id, bool IsActive)
        {
            var res = await _context.Groups.FindAsync(id);
            res.IsActive = IsActive;
            _context.SaveChanges();
            return "Update Group Success";

        }
    }
}
