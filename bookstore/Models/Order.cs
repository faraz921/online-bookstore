using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bookstore.Models
{
    public class Order
    {
        [Key]
        public int order_id { get; set; }
        public int customer_id { get; set; }
        public DateTime order_date { get; set; }
        public decimal total_amount { get; set; }
        public string? order_status { get; set; }
        public string? payment_method { get; set; }
        public string? shipping_address { get; set; }

        // Navigation property
        [ForeignKey("customer_id")]
        public virtual Customer? Customer { get; set; }
    }
}