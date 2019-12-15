using System;
using System.ComponentModel.DataAnnotations;

namespace TicketSystem.Models {
    public class Ticket {
        [Key]
        public Guid TicketId { get; set; }
        public string MovieTitle { get; set; }
        public int Seat { get; set; }
        public int Row { get; set; }

        [DataType (DataType.Date)]
        public DateTime Date { get; set; }

    }
}