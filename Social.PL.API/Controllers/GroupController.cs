using AutoMapper;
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
    public class GroupController : ControllerBase
    {
        private IGroupService _GroupService { get; set; }
        public GroupController(IGroupService GroupService)
        {
            _GroupService = GroupService;
        }

        [HttpPut("ActiveOrDeactiveGroup/{id}")]
        public async Task<IActionResult> ActiveOrDeactiveGroup (int id , [FromBody] bool IsActive)
        {

            try
            {
                var res = await _GroupService.ActiveOrDeActivePages(id,IsActive);
                return Ok(res);
            }
            catch (Exception ex)
            {
                IEnumerable<string> errors = [ex.Message];
                return BadRequest(ApiResponse<Group>.FailResponse("Faild to Update Group", errors));
            }
        }
    }
}
