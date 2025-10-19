using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Domain.Entity
{
    public class Country:BaseEntity
    {
        public string CountryName { get; set; } = string.Empty;


        // Countru Has Many Users 1--->M
        public virtual ICollection<User> Users { get; set; }
    }
}
