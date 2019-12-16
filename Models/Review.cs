using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketSystem.Models 
{
    [Table ("reviews")]
    public class Review 
    {
        public int ReviewId { get; set; }
        public int CustomerId { get; set; }
        public int ProductId { get; set; }

        [DataType (DataType.Date)]
        public DateTime DateCreated { get; set; }
    }
}