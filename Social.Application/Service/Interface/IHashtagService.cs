using Social.Application.DTO;
using Social.Domain.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Application.Service.Interface
{
    public interface IHashtagService
    {
        Task<HashTag> UpdateHashtag(HashTagDTO dto);
        Task<string> DeleteHashtag(int id);
    }
}
