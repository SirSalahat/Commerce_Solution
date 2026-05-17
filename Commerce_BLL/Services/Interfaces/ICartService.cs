using Commerce_DAL.DTO.DTORequests;
using Commerce_DAL.DTO.DTOResponses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Commerce_BLL.Services.Interfaces
{
   public interface ICartService
    {
       public bool AddtoCart(CartRequest cart, string UserId);
       public CartSummaryResponse CartSummaryResponse(string UserId);
        public bool RemoveCart(string UserId);

    }
}
