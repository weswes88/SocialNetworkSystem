using Social.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Domain.Interface
{
    public interface IGroupRepository:IRepository<Group>
    {
        Task<string> ActiveOrDeActiveGroups(int id, bool IsActive);
    }
}
