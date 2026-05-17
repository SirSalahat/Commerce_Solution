using Commerce_DAL.DTO.DTOResponses;
using Commerce_DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Commerce_DAL.Repositories.Interfaces
{
    public interface IUserRepository
    {
        public Task<List<ApplicationUser>> GetUsers();
        public bool? GetUserById(ApplicationUser id);
        public Task<int> ChangeRole(string UserId, string RoleName);

    }
}
