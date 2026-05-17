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
    public class ProductRepository: GenericRepository<Product>, IProductRepository
    {
        private readonly ApplicationDbContext context;

        public ProductRepository(ApplicationDbContext context) : base(context)
        {
            this.context = context;
        }

        public int DecreaseQuantity(List<(int Id, int Quantity)> Items)
        {
            var productList = Items.Select(x => x.Id).ToList();
            var Products = context.Products.Where(x => productList.Contains(x.ProductId)).ToList();

            foreach (var product in Products)
            {
                var item = Items.FirstOrDefault(x => x.Id == product.ProductId);
                if (item.Quantity > product.Count)
                {
                    throw new InvalidOperationException($"Not enough quantity for product {product.Name}");
                }
                product.Count -= item.Quantity;
            }
            return context.SaveChanges();
        }
    }
}
