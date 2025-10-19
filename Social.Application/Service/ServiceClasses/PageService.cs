using Social.Application.Service.Interface;
using Social.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Application.Service.ServiceClasses
{
    public class PageService : IPageService
    {
        private IPageRepository _pageRepository;
        public PageService(IPageRepository pageRepository)
        {
            _pageRepository = pageRepository;
        }
        public async Task<string> ActiveOrDeActivePages(int id , bool IsActive)
        {
            return await _pageRepository.ActiveOrDeActivePages(id, IsActive);
        }
    }
}
