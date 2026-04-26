using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Commerce_DAL.DTO.DTOResponses
{
    public class CartSummaryResponse
    {
        public List<CartResponse> Carts { get; set; }
        public decimal TotalPrice => Carts.Sum(c => c.PriceTotal);
    }
}
