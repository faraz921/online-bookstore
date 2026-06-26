using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bookstore.Models
{
    public class Cart
    {
        [Key]
        public int cart_id { get; set; }
        public int customer_id { get; set; }
        public int product_id { get; set; }
        public int quantity { get; set; }
        public DateTime added_date { get; set; }

        // Navigation property - YEH IMPORTANT HAI
        [ForeignKey("product_id")]
        public virtual Product? Product { get; set; }

        [ForeignKey("customer_id")]
        public virtual Customer? Customer { get; set; }
    }
}