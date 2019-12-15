using System;
using System.ComponentModel.DataAnnotations;

class Ticket {
    [Key]
    private Guid TicketId { get; set; }
    private string MovieTitle { get; set; }
    private int Seat { get; set; }
    private int Row { get; set; }

    [DataType (DataType.Date)]
    private DateTime Date { get; set; }

}