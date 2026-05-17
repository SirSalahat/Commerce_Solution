using Commerce_DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Commerce_DAL.Repositories.Interfaces
{
   public interface IOrderItemRepository
    {
     
        public int Add(List<OrderItem> order);
    }
}
