using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketSystem.Models {
    [Table ("shippings")]
    public class Shipping {
        public int ShippingId { get; set; }

        [MaxLength (100)]
        public string ShippingType { get; set; }

        [DataType ("decimal(6,2")]
        public decimal ShippingCost { get; set; }
        public int ShippingRegionId { get; set; }
    }
}