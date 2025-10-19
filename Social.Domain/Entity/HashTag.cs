using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Domain.Entity
{
    public class HashTag :BaseEntity
    {
        public string Name  { get; set; } = string.Empty;

        // hashtag has many posts reverse prob
        public virtual ICollection<Post> Posts { get; set; }
    }
}
