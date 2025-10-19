using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Domain.Entity
{
    public class Address:BaseEntity
    {
        public string City { get; set; } = "";
        public string Town { get; set; } = string.Empty; 
        public string Street { get; set; } = string.Empty;  
        public int FlatNum { get; set; }

        // one address belong to one user -- reverse prob
        public int? UserId { get; set; }
        public virtual User User { get; set; }
    }
}
