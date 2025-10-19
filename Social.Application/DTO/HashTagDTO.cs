using Social.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Application.DTO
{
    public class HashTagDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        //// hashtag has many posts reverse prob
        //public virtual ICollection<Post> Posts { get; set; }
    }
}
