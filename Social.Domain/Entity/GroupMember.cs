using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Domain.Entity
{
    public class GroupMember
    {
        public int id { get; set; }
        public bool IsOwner {  get; set; }

        // reverse prob Group----->user M-M
       
        public int? UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }


        public int? GroupId { get; set; }
        [ForeignKey("GroupId")]
        public Group Group { get; set; }


    }
}
