using Commerce_DAL.DTO.DTORequests;
using Commerce_DAL.DTO.DTOResponses;
using Commerce_DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Commerce_BLL.Services.Interfaces
{
  public interface IUserService
    {
        public  Task<List<UserResponse>> GetUsers();
            public Task<UserResponse> GetUserById(string id);
        public  Task<string> Blockuser(string UserId,int days);
        public  Task<bool> UnBlockuser(string UserId);
        public  Task<bool> IsBlocked(string UserId);
        public Task<bool> ChangeRole(string UserId,string RoleName);
   
    }


}
