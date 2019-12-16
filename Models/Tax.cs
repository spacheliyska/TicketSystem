using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketSystem.Models 
{
    [Table ("taxes")]
    public class Tax 
    {
        public int TaxId { get; set; }

        [MaxLength (100)]
        public string TaxType { get; set; }
        public float TaxPercentage { get; set; }
    }
}