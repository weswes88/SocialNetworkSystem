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
    public class PostService : IPostService
    {
        private IUnitOfWork _unitOfWork { get; set; }
        private IMapper _mapper;
        public PostService(IUnitOfWork unitOfWork , IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Post> CreatPost(Post post)
        {
            return await _unitOfWork.Repository<Post>().AddAsync(post);
        }

        public async Task<IEnumerable<Post>> GetPosts()
        {
            return await _unitOfWork.Repository<Post>().GetAllAsync();
        }
        public async Task DeletePost(int id)
        {
            await _unitOfWork.Repository<Post>().DeleteAsync(id);
        }

        public async Task<Post>UpdatePost(PostDTO DTO)
        {
            var map =_mapper.Map<Post>(DTO);
            var res = await _unitOfWork.Repository<Post>().UpdateAsync(map);
            return res;
        }
    }
}
