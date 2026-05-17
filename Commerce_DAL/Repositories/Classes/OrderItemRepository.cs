using Commerce_DAL.ApplicationDbContextFolder;
using Commerce_DAL.Models;
using Commerce_DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Commerce_DAL.Repositories.Classes
{
   public class OrderItemRepository:IOrderItemRepository
    {
        private readonly ApplicationDbContext context;

        public OrderItemRepository(ApplicationDbContext context)
        {
            this.context = context;
        }

        public int Add(List<OrderItem> order)
        {
            context.OrderItems.AddRange(order);
            return context.SaveChanges();
        }
    }
}
