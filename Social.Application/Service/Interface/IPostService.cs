using Social.Application.DTO;
using Social.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Application.Service.Interface
{
    public interface IPostService 
    {
       Task<Post> CreatPost (Post post);
       Task<IEnumerable<Post>> GetPosts();
       Task DeletePost(int id);
       Task<Post> UpdatePost(PostDTO DTO);
    }
}
