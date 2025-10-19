using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Domain.Entity
{
    public class PageMember
    {
        public int id { get; set; }
        public bool IsOwner {  get; set; }

        // reverse prob pages----->user M-M
       
        public int? UserId { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; }


        public int? PageId { get; set; }
        [ForeignKey("PageId")]
        public Page Page { get; set; }


    }
}
