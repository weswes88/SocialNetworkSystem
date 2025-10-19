using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Hosting;
using Social.Application.Service.Interface;
using Social.Application.Shared;
using Social.Domain.Entity;

namespace Social.PL.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PageController : ControllerBase
    {
        private IPageService _pageService;
        public PageController(IPageService pageService)
        {
            _pageService = pageService;
        }

        [HttpPut("ActiveOrDeActivePages/{id}")]
        public async Task<IActionResult> ActiveOrDeActivePages(int id ,[FromBody] bool IsActive)
        {
            try
            {
                var res = await _pageService.ActiveOrDeActivePages(id, IsActive);
                return Ok(res);
            }
            catch (Exception ex)
            {
                IEnumerable<string> errors = [ex.Message];
                return BadRequest(ApiResponse<Page>.FailResponse("Faild to Load Page", errors));
            }

        }
    }
}
