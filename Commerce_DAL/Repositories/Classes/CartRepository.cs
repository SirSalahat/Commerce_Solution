using Commerce_DAL.ApplicationDbContextFolder;
using Commerce_DAL.Models;
using Commerce_DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Commerce_DAL.Repositories.Classes
{
    public class CartRepository : ICartRepository
    {
        private readonly ApplicationDbContext _applicationDbContext;

        public CartRepository(ApplicationDbContext applicationDbContext)
        {
            _applicationDbContext = applicationDbContext;
        }
        public int AddtoCart(Cart cart)
        {
            _applicationDbContext.Carts.Add(cart);
            return _applicationDbContext.SaveChanges();
        }

        public List<Cart> GetCart(string id)
        {
            return _applicationDbContext.Carts.Include(x=>x.Products).Where(z=>z.UserId== id).ToList();
            ;




        }
    }
}
