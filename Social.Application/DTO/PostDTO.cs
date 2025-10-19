using Social.Domain.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Application.DTO
{
    public class PostDTO
    {
        public int Id { get; set; }
        public string Content { get; set; } = "";
        public DateTime Date { get; set; } = DateTime.Now;
        public string Image { get; set; } = "";
        public char Privacy { get; set; } = 'P';    // P-Public - R=private
        public bool IsHide { get; set; } = false;
        public char Status { get; set; } = 'P';  // A- Approved  P-Pending  R-Rejected



        //post has many Comments 1----->many
        //public virtual ICollection<Comment> Comments { get; set; }


        //one post belong to one user ---->Reverse Prob
        //public int? UserId { get; set; }
        //[ForeignKey("UserId")]
        //public virtual User User { get; set; }


        // Post has many hashtags reverse prob
        //public virtual ICollection<HashTag> HashTags { get; set; }

        //bridge between post----->page
        //public ICollection<Page> Pages { get; set; }

        //bridge between post----->Group
        //public ICollection<Group> Groups { get; set; }
    }
}
