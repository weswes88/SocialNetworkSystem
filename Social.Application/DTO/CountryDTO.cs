using Social.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Application.DTO
{
    public class CountryDTO
    {
        public string CountryName { get; set; } = string.Empty;

        public UserDTO Users { get; set; }
    }
}
