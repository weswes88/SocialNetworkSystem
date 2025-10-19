using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Domain.Entity
{
    public class User :BaseEntity
    {
        public string UserName { get; set; } = "";
        public string Password { get; set; } = "";
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public int Age { get; set;}
        public string Job { get; set; } = "";
        public char Gender { get; set; } = 'M';
        public string marital_status { get; set; } = "";

        ///User has many posts 1------>Many
        public virtual ICollection<Post> Posts { get; set; }

        // One User Belong to One Country --->reverse prob
        public int? CountryId { get; set; }
        [ForeignKey("CountryId")]
        public virtual Country Country { get; set; }

        // user has many addresses 1---->M
        public virtual ICollection<Address> Addresses { get; set; }

        // user has many phones 1---->M
        public virtual ICollection<Phone> Phones { get; set; }

        //bridge between pages----->user
        public ICollection<PageMember> Members { get; set; }

        //bridge between Group----->user
        public ICollection<GroupMember> GroupMembers { get; set; }


    }
}
