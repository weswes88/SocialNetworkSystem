using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Domain.Entity
{
    public class Page:BaseEntity
    {
        public string PageName { get; set; } = string.Empty;
        public string PageTitle { get; set; } = string.Empty;
        public string About { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;
        //bridge between pages----->user
        public ICollection<PageMember> Members { get; set; }

        //bridge between pages----->Post
        public ICollection<Post> Posts { get; set; }
    }
}
