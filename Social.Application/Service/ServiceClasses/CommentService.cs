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
    public class CommentService :ICommentService
    {
        private IUnitOfWork _unitOfWork;
        private ICommentRepository _commentRepository;
        public CommentService(IUnitOfWork unitOfWork , ICommentRepository commentRepository)
        {
            _unitOfWork = unitOfWork;
            _commentRepository = commentRepository;
        }

        public async Task <string> DeleteComment(int id)
        {
           await _unitOfWork.Repository<Comment>().DeleteAsync(id);
           return "Record Deleted Sucessfuly";
        }
        public async Task <string> HideOrUnHideComment (int id , bool IsHide)
        {
            var res = await _commentRepository.HideOrUnHideComments(id,IsHide);
            return res;
        }
    }
}
