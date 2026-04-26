using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Commerce_DAL.Models
{
    public enum OrderStatus
    {
        Pending,
        Processing,
        Shipped,
        Delivered,
        Cancelled
    }
    public enum PaymentMethodEnum
    {
        Cash,Visa }
    public class Order
    {
        public int Id { get; set; }

        public DateTime OrderDate { get; set; }
        public DateTime ShippedDate { get; set; }
        public OrderStatus Status { get; set; }
        public PaymentMethodEnum PaymentMethodEnum { get; set; }
        public decimal TotalAmount { get; set; }
        public string? PaymentId { get; set; }

        public string? CarrierName { get; set; }
        public string? TrackingNumber { get; set; }
        public string UserId { get; set; }
        public ApplicationUser User     { get; set; }
    }
}
