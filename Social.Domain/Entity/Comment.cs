using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Domain.Entity
{
    public class Comment :BaseEntity
    {
        public string Content { get; set; } = "";
        public DateTime Date { get; set; }=DateTime.Now;
        public string Image { get; set; } = "";
        public bool IsHide { get; set; } = false;

        // One Comment belong to One Post ----> reverse prob
        public int? PostId {  get; set; }
        [ForeignKey("PostId")]
        public virtual Post Post { get; set; }

        // Selef Relation Comment && replyes
        public int? ParentId { get; set; }
        public virtual ICollection<Comment> Comments { get; set; }
    }
}
