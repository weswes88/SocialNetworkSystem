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
    public class PageRepositroy : Repository<Page>, IPageRepository
    {
        public PageRepositroy(ApplicationDBContext _context)
            : base(_context)
        {
        }

        public async Task<string> ActiveOrDeActivePages(int id , bool IsActive)
        {
            var res = await _context.Pages.FindAsync(id);
            res.IsActive = IsActive;
            _context.SaveChanges();
            return "Update page Success";

        }
    }
}
