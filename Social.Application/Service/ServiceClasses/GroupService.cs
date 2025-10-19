using AutoMapper;
using Social.Application.DTO;
using Social.Application.Service.Interface;
using Social.Domain.Entity;
using Social.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Social.Application.Service.ServiceClasses
{
    public class GroupService : IGroupService
    {
        private IGroupRepository _groupRepository;
        public GroupService(IGroupRepository groupRepository)
        {
            _groupRepository = groupRepository;  
        }
        public async Task<string> ActiveOrDeActivePages(int id, bool IsActive)
        {
            return await _groupRepository.ActiveOrDeActiveGroups(id, IsActive);
        }

    }
}
