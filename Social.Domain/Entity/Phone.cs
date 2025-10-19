using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Domain.Entity
{
    public class Phone :BaseEntity
    {
        public string PhoneNumber { get; set; } = "";

        //one phone belong to one user reverse prob
        public int? UserId {  get; set; }
        public virtual User User { get; set; }

    }
}
