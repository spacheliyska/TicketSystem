using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketSystem.Models 
{

    [Table ("products")]
    public class Product 
    {
        [Key]
        public int ProductId { get; set; }

        [MaxLength (50)]
        public string Name { get; set; }

        [MaxLength (int.MaxValue)]
        public string Description { get; set; }

        [DataType ("decimal(5,2")]
        public decimal Price { get; set; }

        [MaxLength (50)]
        public string Thumbnail { get; set; }

        [MaxLength (50)]
        public string Image { get; set; }
        public bool PromoFront { get; set; }
        public bool PromoDept { get; set; }

    }
}