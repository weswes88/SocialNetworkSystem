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
    public class HashtagRepository : Repository<HashTag>, IHashtagRepository
    {
        public HashtagRepository(ApplicationDBContext _context) 
            : base(_context)
        {

        }
    }
}
