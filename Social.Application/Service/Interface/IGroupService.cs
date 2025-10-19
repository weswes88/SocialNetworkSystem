using Social.Application.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Application.Service.Interface
{
    public interface IGroupService
    {
        Task<string> ActiveOrDeActivePages(int id, bool IsActive);

    }
}
