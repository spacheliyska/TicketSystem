using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TicketSystem.Models 
{
    [Table ("audits")]
    public class Audit 
    {
        public int AuditId { get; set; }
        public int OrderId { get; set; }
        public DateTime DateStamp { get; set; }

        [MaxLength (512)]
        public string Message { get; set; }
        public int MessageNumber { get; set; }
    }
}