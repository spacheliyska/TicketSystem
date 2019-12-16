using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketSystem.Models 
{
    [Table ("shopping_carts")]
    public class ShoppingCart 
    {
        public int CartId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }

        [MaxLength (1000)]
        public string Attributes { get; set; }
        public DateTime DateAdded { get; set; }
    }
}