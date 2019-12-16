using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketSystem.Models 
{
    [Table ("departments")]
    public class Department
     {
        [Key]
        public int DepartmentId;
        [MaxLength (50)]
        public string Name;
        [MaxLength (100)]
        public string Description;
    }
}