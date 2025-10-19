using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Social.Application.Service.Interface;
using Social.Application.Shared;
using Social.Domain.Entity;

namespace Social.PL.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentController : ControllerBase
    {
        private ICommentService _commentService;

        public CommentController(ICommentService commentService)
        {
            _commentService = commentService;
        }

        [HttpDelete("DeleteComment{id}")]
        public async Task<IActionResult> DeleteComment ([FromRoute] int id)
        {
            try
            {
                var res = await _commentService.DeleteComment(id);
                return Ok(res);
            }
            catch (Exception ex)
            {

                IEnumerable<string> error = [ex.Message];
                return BadRequest(ApiResponse<Comment>.FailResponse("Faild To Delete Comment",error));
            }
        }

        [HttpPut("HideOrUnHideComment{id}")]
        public async Task<IActionResult> HideOrUnHideComment(int id , [FromBody] bool IsHide)
        {
            try
            {
                var res = await _commentService.HideOrUnHideComment(id,IsHide);
                return Ok(res);
            }
            catch (Exception ex)
            {

                IEnumerable<string> error = [ex.Message];
                return BadRequest(ApiResponse<Comment>.FailResponse("Faild To Delete Comment", error));
            }
        }
    }
}
