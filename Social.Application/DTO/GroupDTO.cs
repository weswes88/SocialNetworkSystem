using Social.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Application.DTO
{
    public class GroupDTO
    {
        public int Id { get; set; }
        public string GroupName { get; set; } = "";
        public string GroupTitle { get; set; } = "";
        public string About { get; set; } = "";
        public string Description { get; set; } = "";
        public bool IsActive { get; set; } = true;

        //bridge between Group----->user
        //public List<GroupMemberDTO> GroupMembers { get; set; }

        //bridge between Group----->Post
        //public List<PostDTO> Posts { get; set; }
    }
}
