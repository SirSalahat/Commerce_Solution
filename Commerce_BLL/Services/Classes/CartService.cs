using Commerce_BLL.Services.Interfaces;
using Commerce_DAL.DTO.DTORequests;
using Commerce_DAL.DTO.DTOResponses;
using Commerce_DAL.Models;
using Commerce_DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Commerce_BLL.Services.Classes
{
    public class CartService : ICartService
    {
        private readonly ICartRepository _cartRepository;
        public UserManager<ApplicationUser> _UserManager;
        public CartService(ICartRepository cartRepository,UserManager<ApplicationUser> userManager)
        {
            _cartRepository = cartRepository;
            _UserManager = userManager;
        }



        public bool AddtoCart(CartRequest request, string UserId)
        {

            var newItem=new Cart()
            {
                ProductId = request.ProductId,
                UserId = UserId,
                Count = 1
            };
            return _cartRepository.AddtoCart(newItem)>0;
        }

        public CartSummaryResponse CartSummaryResponse(string UserId)
        {
            var cartitem = _cartRepository.GetCart(UserId);
            var response = new CartSummaryResponse()
            {
                Carts=cartitem.Select(x=>new CartResponse{
                    ProductId = x.ProductId,
                    UserId = x.UserId,
                    Count = x.Count,
                    Product = x.Products,
                    Price = x.Products.Price
                }).ToList(),
                TotalPrice=cartitem.Sum(x => x.Products.Price * x.Count)
            };
            return response;
        }

        public bool RemoveCart(string UserId)
        {
           return _cartRepository.RemoveCart(UserId);

        }
    }
}
