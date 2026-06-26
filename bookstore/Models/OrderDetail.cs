using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bookstore.Models
{
    public class OrderDetail
    {
        [Key]
        public int order_detail_id { get; set; }
        public int order_id { get; set; }
        public int product_id { get; set; }
        public int quantity { get; set; }
        public decimal price { get; set; }

        [ForeignKey("order_id")]
        public virtual Order? Order { get; set; }

        [ForeignKey("product_id")]
        public virtual Product? Product { get; set; }
    }
}