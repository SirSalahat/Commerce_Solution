using Commerce_DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Commerce_DAL.Repositories.Interfaces
{
   public interface IOrderRepository
    {
        public Order? HandelPaymentSuccessProcess(int order);
        public Order? GetUserByOrder(int orderId);
        public Order? AddOrder(Order order);
    
    }
}
