using Social.Domain.Entity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Application.DTO
{
    public class UserDTO
    {
        public string UserName { get; set; } = "";
        public string Password { get; set; } = "";
        public string Name { get; set; } = "";
        public string Email { get; set; } = "";
        public int Age { get; set; }
        public string Job { get; set; } = "";
        public char Gender { get; set; } = 'M';
        public string marital_status { get; set; } = "";

        public PostDTO Posts { get; set; }

        public CountryDTO Country { get; set; }

        public AddressDTO Addresses { get; set; }

        public PhoneDTO Phones { get; set; }

        public PageMemberDTO Members { get; set; }

        public GroupMemberDTO GroupMembers { get; set; }

    }
}
