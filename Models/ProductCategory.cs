using System.ComponentModel.DataAnnotations.Schema;

namespace TicketSystem.Models 
{
    [Table ("product_categories")]
    public class ProductCategory 
    {
        public int ProductId { get; set; }
        public int CategoryId { get; set; }
    }
}