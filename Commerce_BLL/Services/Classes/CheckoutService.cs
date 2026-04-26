using Commerce_BLL.Services.Interfaces;

using Commerce_DAL.DTO.DTORequests;
using Commerce_DAL.DTO.DTOResponses;
using Commerce_DAL.Repositories.Interfaces;
using Stripe.Checkout;
using Stripe;
using System;

using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Commerce_DAL.Models;

namespace Commerce_BLL.Services.Classes
{
    public class CheckoutService : ICheckoutService
    {
        private readonly ICartRepository cartRepository;
        private readonly IOrderRepository _orderRepository;
 public IOrderItemRepository OrderItemRepository;
        public CheckoutService(ICartRepository cartRepository,IOrderRepository orderRepository, IOrderItemRepository orderItemRepository)
        {
            this.cartRepository = cartRepository;
           _orderRepository = orderRepository;
            OrderItemRepository = orderItemRepository;
        }

       

        public bool HandelPaymentSuccessProcess(int order)
        {
           var user = _orderRepository.HandelPaymentSuccessProcess(order);
            if (user != null)
            {

                return true;
            }
            return false;
        }

        public CheckoutResponse PaymentCheckout(CheckoutRequest request, string UserId, HttpRequest Request)
        {
            var useritems=cartRepository.GetCart(UserId);
            if (!useritems.Any())
            {
               return new CheckoutResponse
                {
                    message = "No items in the cart to checkout.",
                    success = false
                };
             
            }

            var order = new Order
            {
                UserId = UserId,
                OrderDate = DateTime.UtcNow,
                TotalAmount = useritems.Sum(x => x.Products.Count * x.Products.Price),
                PaymentMethodEnum = request.PaymentMethod == Commerce_DAL.DTO.DTORequests.PaymentMethod.visa ? PaymentMethodEnum.Visa : PaymentMethodEnum.Cash,

            };
            _orderRepository.AddOrder(order);
            if (request.PaymentMethod == Commerce_DAL.DTO.DTORequests.PaymentMethod.visa)
            {
                order.Status = OrderStatus.Processing
                    
                    
                    ;
                var carts = cartRepository.GetCart(order.UserId);


                foreach ( var cartitem in carts)
                {
                    var orderitem = new OrderItem
                    {
                        OrderId = order.Id,
                        ProductId = cartitem.ProductId
                    };
                    OrderItemRepository.Add(orderitem);

                }

                var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
            {
            },
                Mode = "payment",
                SuccessUrl = $"{Request.Scheme}://{Request.Host}/api/Customer/Payment/success/{order.Id}",
                CancelUrl = $"{Request.Scheme}://{Request.Host}/checkout/cancel",
                     SubmitType= "pay"
                 };
                foreach (var item in useritems)
                {
                    options.LineItems.Add(new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            Currency ="USD" ,
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = item.Products.Name,

                            },
                            UnitAmount = item.Count,
                        },
                        Quantity = (long)item.Products.Price,
                    });
                    
                }

            var service = new SessionService();
            var session = service.Create(options);
                order.PaymentId = session.Id;
                return new CheckoutResponse
                {
                    message = "Checkout session created successfully.",
                    success = true,
                  //  SessionId = Convert.ToInt32(session.Id)
                  Url = session.Url ,
                PaymentId=session.Id
                };
            }
            if(request.PaymentMethod == Commerce_DAL.DTO.DTORequests.PaymentMethod.cash)
            {
            }
            return new CheckoutResponse
            {
                message = "Invalid payment method.",
                success = false,
              
            };
        }
    }
}
