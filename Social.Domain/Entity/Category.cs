using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Domain.Entity
{
    public class Category : BaseEntity
    {
        public string CatName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
