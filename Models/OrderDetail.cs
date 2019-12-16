using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketSystem.Models 
{
    [Table ("order_details")]
    public class OrderDetail 
    {
        public int OrderId { get; set; }
        public int ProductId { get; set; }

        [MaxLength (50)]
        public string ProductName { get; set; }
        public int Quantity { get; set; }

        [DataType ("decimal(5,2")]
        public decimal UniCost { get; set; }
        public int SubTotal { get; set; }
    }
}