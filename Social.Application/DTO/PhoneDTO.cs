using Social.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Application.DTO
{
    public class PhoneDTO
    {
        public string PhoneNumber { get; set; } = "";

        public UserDTO User { get; set; }
    }
}
