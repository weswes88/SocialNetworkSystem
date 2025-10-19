using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Social.Application.DTO;
using Social.Application.Service.Interface;
using Social.Application.Service.ServiceClasses;
using Social.Application.Shared;
using Social.Domain.Entity;

namespace Social.PL.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HashtagController : ControllerBase
    {
        private readonly IHashtagService _hashtagService;
        public HashtagController(IHashtagService hashtagService)
        {
            _hashtagService = hashtagService;
        }

        [HttpPut("UpdateHashtag")]
        public async Task<IActionResult> UpdateHashtag([FromBody] HashTagDTO dto)
        {
            try
            {
                var res = await _hashtagService.UpdateHashtag(dto);
                return Ok(res);
            }
            catch (Exception ex)
            {

                IEnumerable<string> error = [ex.Message];
                return BadRequest(ApiResponse<Comment>.FailResponse("Faild To Delete Comment", error));
            }
        }

        [HttpDelete("DeleteHashtag/{id}")]
        public async Task<IActionResult> DeleteHashtag([FromRoute] int id)
        {
            try
            {
                var res =await _hashtagService.DeleteHashtag(id);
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
