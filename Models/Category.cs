using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketSystem.Models 
{
    [Table ("categories")]
    public class Category 
    {
        public int CategoryId { get; set; }
        public int DepartmentId { get; set; }

        [MaxLength (50)]
        public string Name { get; set; }

        [MaxLength (100)]
        public string Description { get; set; }

    }
}