using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Commerce_DAL.DTO.DTOResponses
{
  public  class CheckoutResponse
    {
        public bool success { get; set; }
        public string message { get; set; }
        public string? PaymentId { get; set; }
        public string? SessionId { get; set; }
        public string? Url { get; set; }

    }
}
