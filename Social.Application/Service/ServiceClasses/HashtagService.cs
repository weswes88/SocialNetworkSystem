using AutoMapper;
using Social.Application.DTO;
using Social.Application.Service.Interface;
using Social.Domain.Entity;
using Social.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Application.Service.ServiceClasses
{
    public class HashtagService :IHashtagService
    {
        private readonly IUnitOfWork _unitOfWork;
        private IMapper _mapper;
        public HashtagService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork=unitOfWork;
            _mapper = mapper;
        }

        public async Task<HashTag> UpdateHashtag(HashTagDTO dto)
        {
            var map = _mapper.Map<HashTag>(dto);
            var res = await _unitOfWork.Repository<HashTag>().UpdateAsync(map);
            return res;
        }

        public async Task<string> DeleteHashtag(int id)
        {
            
            await _unitOfWork.Repository<HashTag>().DeleteAsync(id);
            return "Hashtag Deleted Sucessfuly";
        }
    }
}
