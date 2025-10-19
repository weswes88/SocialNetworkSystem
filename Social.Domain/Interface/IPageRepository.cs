using Social.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Domain.Interface
{
    public interface IPageRepository :IRepository<Page>
    {
        Task<string> ActiveOrDeActivePages(int id, bool IsActive);
    }
}
