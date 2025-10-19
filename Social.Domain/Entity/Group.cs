using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Domain.Entity
{
    public class Group:BaseEntity
    {
        public string GroupName { get; set; } = "";
        public string GroupTitle { get; set; } = "";
        public string About { get; set; } = "";
        public string Description { get; set; } = "";
        public bool IsActive  { get; set; } = true;

        //bridge between Group----->user
        public ICollection<GroupMember> GroupMembers { get; set; }

        //bridge between Group----->Post
        public ICollection<Post> Posts { get; set; }

    }
}
