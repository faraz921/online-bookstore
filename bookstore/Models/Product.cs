using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bookstore.Models
{
    public class Product
    {
        [Key]
        public int product_id { get; set; }
        public string? product_name { get; set; }
        public decimal product_price { get; set; }
        public string? product_description { get; set; }
        public string? product_image { get; set; }
        public string? product_pdf { get; set; }  // ← PDF FIELD ADDED
        public int cat_id { get; set; }

        [ForeignKey("cat_id")]
        public virtual Category? Category { get; set; }
    }
}