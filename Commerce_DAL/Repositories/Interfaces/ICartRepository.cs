using Commerce_DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Commerce_DAL.Repositories.Interfaces
{
   public interface ICartRepository
    {
      int AddtoCart(Cart cart);
        public List<Cart> GetCart(string id);
        bool RemoveCart(string UserId);
    }
}
