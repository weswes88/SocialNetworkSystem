using Social.Domain.Entity;
using Social.Domain.Interface;
using Social.Infrastructure.Presistance.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Infrastructure.Presistance.Repository
{
    public class CommentRepository : Repository<Comment> , ICommentRepository
    {
        public CommentRepository(ApplicationDBContext _context) 
            : base(_context)
        {

        }

        public async Task<string> HideOrUnHideComments (int id , bool IsHide)
        {
            var res = await _context.Comments.FindAsync(id);
            if (res != null) {
                res.IsHide = IsHide;
                _context.Comments.Update(res);
                _context.SaveChanges();
                return "Comments Updated Syccessfuly";
            }
            else
            {
                return "Failed To Updated Comment";
            }

        }
    }
}
