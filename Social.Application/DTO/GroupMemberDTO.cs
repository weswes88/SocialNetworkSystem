using Social.Domain.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Application.DTO
{
    public class GroupMemberDTO
    {
        public int id { get; set; }
        public bool IsOwner { get; set; }

        
        public UserDTO? User { get; set; }

        public GroupDTO? Group { get; set; }
    }
}
