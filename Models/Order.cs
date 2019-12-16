using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketSystem.Models 
{
    [Table ("orders")]
    public class Order 
    {
        public int OrderId { get; set; }
        public DateTime DateCreated { get; set; }
        public DateTime DateShipped { get; set; }
        public bool Verified { get; set; }
        public bool Completed { get; set; }
        public bool Canceled { get; set; }

        [MaxLength (1000)]
        public string Comments { get; set; }

        [MaxLength (50)]
        public string CustomerName { get; set; }

        [MaxLength (50)]
        public string CustomerEmail { get; set; }

        [MaxLength (500)]
        public string ShippingAddress { get; set; }
        public Guid CustomerId { get; set; }
        public int Status { get; set; }

        [MaxLength (50)]
        public string AuthCode { get; set; }

        [MaxLength (50)]
        public string Reference { get; set; }
        public int TaxId { get; set; }
        public int ShippingId { get; set; }
    }
}