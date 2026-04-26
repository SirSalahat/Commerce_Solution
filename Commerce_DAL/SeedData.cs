using Commerce_DAL.ApplicationDbContextFolder;
using Commerce_DAL.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Commerce_DAL
{
   public class SeedData
    {
        private readonly ApplicationDbContext context;
        private readonly UserManager<ApplicationUser> _userManager;

        public SeedData(ApplicationDbContext _context,UserManager<ApplicationUser> _UserManager)
        {
            context = _context;
            _userManager = _UserManager;
        }
        public async Task Migration() { 
        
        if (context.Database.GetPendingMigrations().Any())
            {
                context.Database.Migrate();

            }
            if (!context.Categories.Any())
            {
                var category = new Category
                {
                    Name = "Electronics"
                };
                context.Categories.Add(category);
            }

            if (!context.Roles.Any())
            {
                var role=new IdentityRole
                {
                    Name = "Admin",
                    NormalizedName = "ADMIN"
                };
                var role2 = new IdentityRole
                {
                    Name = "Customer",
                    NormalizedName = "CUSTOMER"
                };
                context.Roles.Add(role);
                context.Roles.Add(role2);
            }
            if ( !await context.Users.AnyAsync()) 
            {
                var User1 = new ApplicationUser()
                {
                    Name = "Admin",
                    UserName = "Admin",
                    Email = "Admin@gmail.com",
                    PhoneNumber = "999999999999",

                };
                var User2 = new ApplicationUser()
                {

                    Name = "Customer",
                    UserName = "Customer",
                    Email = "Customer@gmail.com",
                    PhoneNumber = "999999999999",
                };
              await  _userManager.CreateAsync(User1, "@Abd123");
                await _userManager.CreateAsync(User2, "@Abd123");
                await _userManager.AddToRoleAsync(User1, "Admin");
                await _userManager.AddToRoleAsync(User2, "Customer");

            }
            await context.SaveChangesAsync();
        }
    }
}
