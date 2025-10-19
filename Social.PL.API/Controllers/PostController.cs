using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Social.Application.DTO;
using Social.Application.Service.Interface;
using Social.Application.Shared;
using Social.Domain.Entity;

namespace Social.PL.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostController : ControllerBase
    {
        public IPostService _postService { get; set; }
        public PostController(IPostService postService)
        {
            _postService = postService;
        }

        [HttpGet]
        public async Task<IActionResult> get()
        {
            try
            {
                var posts = await _postService.GetPosts();
                return Ok(ApiResponse<IEnumerable<Post>>.SuccessResponse(posts,"Posts Retreives successfuly"));
            }
            catch (Exception ex)
            {
                IEnumerable<string> errors = [ex.Message];
                return BadRequest(ApiResponse<Post>.FailResponse("Faild to Load Posts", errors));
            }
            
        }


        [HttpPost]
        public async Task<IActionResult> Post(Post post)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage);

                return BadRequest(ApiResponse<Post>.FailResponse("Validation failed.", errors));
            }
            else
            {
                var postt = await _postService.CreatPost(post);
                return Ok(ApiResponse<Post>.SuccessResponse(postt, "Post Created successfuly"));
            }
        }

        [HttpPut("UpdatePost")]
        public async Task<IActionResult> UpdatePost([FromBody] PostDTO dto)
        {
            try
            {
                var res = await _postService.UpdatePost(dto);
                return Ok(ApiResponse<Post>.SuccessResponse(res,"Updated Success"));
            }
            catch (Exception ex)
            {
                IEnumerable<string> errors = [ex.Message];
                return BadRequest(ApiResponse<Post>.FailResponse("Faild to Update post", errors));
            }
        }
    }
}
