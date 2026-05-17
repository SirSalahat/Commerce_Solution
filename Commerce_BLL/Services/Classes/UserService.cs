using Commerce_BLL.Services.Interfaces;
using Commerce_DAL.DTO.DTORequests;
using Commerce_DAL.DTO.DTOResponses;
using Commerce_DAL.Models;
using Commerce_DAL.Repositories.Interfaces;
using Mapster;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Commerce_BLL.Services.Classes
{
    public class UserService : IUserService
    {
        private readonly IUserRepository userRepository;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly IOrderRepository orderRepository;

        public UserService(IUserRepository userService,UserManager<ApplicationUser>userManager,IOrderRepository orderRepository)
        {
            userRepository = userService;
            this.userManager = userManager;
            this.orderRepository = orderRepository;
        }

       
        public async Task<UserResponse >GetUserById(string id)
        {
            var user = await userManager.FindByIdAsync(id);

            var users = userRepository.GetUserById(user).ToString();
            return users.Adapt<UserResponse>();
        }

        public async Task<List<UserResponse>> GetUsers()
        {
            var Userresponselist = new List<UserResponse>();
            var users= await userRepository.GetUsers();
            foreach (var x in users)
            {
              var role=  await userManager.GetRolesAsync(x);
                var userobj=new UserResponse
                {
                    Id = x.Id,
                    Name = x.Name,
                    UserName = x.UserName,
                    Email = x.Email,
                    PhoneNumber = x.PhoneNumber,
                    UserRole = role.FirstOrDefault()
                };
               Userresponselist.Add(userobj);
            }
            return Userresponselist;
        } 
        public async Task<string> Blockuser(string UserId, int days)
        {
            var user = await userManager.FindByIdAsync(UserId);
            if (user == null)
            {
                throw new Exception("User not found");
            }
            user.LockoutEnd=DateTime.Now.AddDays(days);
            var result = await userManager.UpdateAsync(user);
            return result.Succeeded ? "User blocked successfully" : "Failed to block user";
        }
        public async Task<bool> UnBlockuser(string UserId)
        {
            var user = await userManager.FindByIdAsync(UserId);
            if (user == null)
            {
                return false;
            }
            user.LockoutEnd = DateTime.Now;
          await   userManager.UpdateAsync(user);
            return true;


        }

        public async Task<bool> IsBlocked(string UserId)
        {
        
        var user = await userManager.FindByIdAsync(UserId);
            if (user == null)
            {
                throw new Exception("User not found");
            }
            if (user.LockoutEnd > DateTime.Now) {

                return true;
            }
            return false;
        }

        public async Task<bool> ChangeRole(string UserId, string RoleName)
        {
            var user = await userManager.FindByIdAsync(UserId);
            if (user == null)
            {
                return false;
            }
            var userRole=await userManager.GetRolesAsync(user);
         var removerole= await  userManager.RemoveFromRolesAsync(user, userRole);
            var result = await userManager.AddToRoleAsync(user, RoleName);
            return result.Succeeded;
        }



 
    }
}
