using System.ComponentModel.DataAnnotations.Schema;

namespace TicketSystem.Models 
{
    [Table ("product_attribute_values")]
    public class ProductAttributeValue 
    {
        public int ProductId { get; set; }
        public int AttributeValueId { get; set; }
    }
}