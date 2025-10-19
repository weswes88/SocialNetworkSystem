using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Application.Service.Interface
{
    public interface ICommentService
    {
        Task<string> DeleteComment(int id);
        Task<string> HideOrUnHideComment(int id, bool IsHide);
    }
}
