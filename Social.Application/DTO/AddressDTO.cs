using Social.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Application.DTO
{
    public class AddressDTO
    {
        public string City { get; set; } = "";
        public string Town { get; set; } = string.Empty;
        public string Street { get; set; } = string.Empty;
        public int FlatNum { get; set; }

        public UserDTO User { get; set; }
    }
}
