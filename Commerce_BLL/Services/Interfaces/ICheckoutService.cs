using Commerce_DAL.DTO.DTORequests;
using Commerce_DAL.DTO.DTOResponses;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Commerce_BLL.Services.Interfaces
{
   public interface ICheckoutService
    {
        public CheckoutResponse PaymentCheckout(CheckoutRequest request, string UserId,HttpRequest Request);
        public bool HandelPaymentSuccessProcess(int order);
    }
}
