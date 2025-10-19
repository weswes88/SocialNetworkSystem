using Social.Application.Service.Interface;
using Social.Domain.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Social.Application.Service.ServiceClasses
{
    public class UserService :IUserService
    {
        public IUnitOfWork _unitOfWork { get; set; }
        public UserService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
    }
}
