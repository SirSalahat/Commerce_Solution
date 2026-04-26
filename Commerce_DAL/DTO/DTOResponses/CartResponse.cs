using Commerce_DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Commerce_DAL.DTO.DTOResponses
{
   public class CartResponse
    {
        public int ProductId { get; set; }
        public string UserId { get; set; }
        public int Count { get; set; }
        public Product Product{ get; set; }
        public decimal Price{ get; set; }
        public decimal PriceTotal =>Price* Count;
    }
}
