using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketSystem.Models 
{
    [Table ("attribute_values")]
    public class AttributeValue 
    {
        [Key]
        public int AttributeValueId { get; set; }
        public int AttributeId { get; set; }

        [MaxLength (100)]
        public string Value { get; set; }
    }
}