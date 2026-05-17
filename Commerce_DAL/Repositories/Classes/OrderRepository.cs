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
    public class OrderRepository : IOrderRepository
    {
        private readonly ApplicationDbContext _context;

        public OrderRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Order? AddOrder(Order order)
        {

           _context.Orders.Add(order);
            _context.SaveChanges();
            return order;

        }

        public Order? GetUserByOrder(int orderId)
        {
            return _context.Orders.Include(o => o.User).FirstOrDefault(o => o.Id == orderId);
        }

 

    

        public Order? HandelPaymentSuccessProcess(int order)
        {

           return _context.Orders.Include(x => x.User).FirstOrDefault(y => y.Id == order);
            
        }

    }
}
