using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Application.Service.Interface
{
    public interface IPageService
    {
        Task<string> ActiveOrDeActivePages(int id, bool IsActive);
    }
}
