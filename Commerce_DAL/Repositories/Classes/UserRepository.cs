using Commerce_DAL.ApplicationDbContextFolder;
using Commerce_DAL.DTO.DTOResponses;
using Commerce_DAL.Models;
using Commerce_DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Commerce_DAL.Repositories.Classes
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _dbContext;
        public UserRepository(ApplicationDbContext DbContext )
        {
            _dbContext = DbContext;
        }
        public bool? GetUserById(ApplicationUser id)
        {
             _dbContext.Users.Where(u => u.Id == id.Id).FirstOrDefault();
            return true;

        }

        public async Task<List<ApplicationUser>> GetUsers()
        {
           var users= await _dbContext.Users.ToListAsync();
            return users; 

        }
        public async Task<int> ChangeRole(string UserId,string RoleName)
        {
            return await _dbContext.SaveChangesAsync();
        }
    }
}
