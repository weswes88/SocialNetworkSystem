using AutoMapper;
using Social.Application.DTO;
using Social.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Application.Automapper
{
    public class GroupProfile:Profile
    {
        public GroupProfile()
        {
            CreateMap<Group, GroupDTO>().ReverseMap();
        }
    }
}
