using Commerce_BLL.Services.Interfaces;
using Commerce_DAL.DTO.DTORequests;
using Commerce_DAL.DTO.DTOResponses;
using Commerce_DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Commerce_BLL.Services.Classes
{
    public class AuthenticationService : IAuthenticationService
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public RoleManager<IdentityRole> _roleManager;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AuthenticationService(UserManager<ApplicationUser> userManager,RoleManager<IdentityRole> roleManager,SignInManager<ApplicationUser> signInManager )
        {
           _userManager = userManager;
            _roleManager = roleManager;
            _signInManager = signInManager;
        }
        public async Task<LoginResponse> LoginAsync(LoginRequest LoginRequest)
        {
            var getUser = await _userManager.FindByEmailAsync(LoginRequest.Email);
            if (getUser != null)
            {
                var checkPassword = await _userManager.CheckPasswordAsync(getUser, LoginRequest.Password);
                if (checkPassword)
                {
                    var reslut = await _signInManager.CheckPasswordSignInAsync(getUser, LoginRequest.Password, true);
                    if (reslut.Succeeded)
                    {
                        return new LoginResponse
                        {
                            Token = await GenerateToken(getUser)
                        };
                    }
                    else if (reslut.IsLockedOut)
                    {
                        throw new Exception("Account is locked. Please try again later.");
                    }
                    else if(reslut.IsNotAllowed)
                    {
                        throw new Exception("Login is not allowed for this account.");
                    }
                    else
                    {
                        throw new Exception("Something went Wrong");
                    }


                }
                throw new Exception("Invalid email or password");
            }
            throw new Exception("Invalid email or password");
        }

        public async Task<RegisterResponse> RegisterAsync(RegisterRequest registerRequest)
        {
            var setuser = new ApplicationUser
            {

             Name = registerRequest.Name,
                UserName = registerRequest.UserName,
                Email = registerRequest.Email
            };
            if (setuser!=null) {
                var user =await _userManager.CreateAsync(setuser, registerRequest.Password);
                if (user.Succeeded)
                {
                    await _userManager.AddToRoleAsync(setuser, _roleManager.Roles.FirstOrDefault(x=>x.Name=="Customer").ToString());
                    return new RegisterResponse
                    {
                       
                        Token = await GenerateToken(setuser)
                    };
                }
                throw new Exception("Invalid email or password");

            }
            throw new Exception("User registration failed");
        }
        public async Task<string >GenerateToken(ApplicationUser user)
        

            {
            var UserClaims = new List<Claim>()
                {
             
                    new Claim(ClaimTypes.Name,user.Name),
                    new Claim(ClaimTypes.Email,user.Email),
                    new Claim(ClaimTypes.UserData,user.UserName),   
                new Claim (ClaimTypes.NameIdentifier,user.Id.ToString())


                };
            var roles=await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                UserClaims.Add(new Claim(ClaimTypes.Role,role));
            }
            var SecurityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("0c414eab58208759f966b72b8f197d82f6acd22bfd7db906463ced598b7757cb"));
            var credentials = new SigningCredentials(SecurityKey, SecurityAlgorithms.HmacSha256);
            var token=new JwtSecurityToken(

            
                claims: UserClaims,
                expires: DateTime.Now.AddMinutes(15),
                signingCredentials: credentials
                );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

 

}

    
    
}
