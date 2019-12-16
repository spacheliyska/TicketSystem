using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketSystem.Models 
{
    [Table ("attributes")]
    public class Attribute
    {
        [Key]
        public int AttributeId { get; set; }

        [MaxLength (100)]
        public string Name { get; set; }
    }
}