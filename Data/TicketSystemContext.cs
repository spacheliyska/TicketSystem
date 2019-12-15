using Microsoft.EntityFrameworkCore;

namespace TicketSystem.Data {
    public class TicketSystemContext : DbContext {
        public TicketSystemContext (
            DbContextOptions<TicketSystemContext> options) : base (options) {

        }
        protected override void OnModelCreating (ModelBuilder modelBuilder) {
            modelBuilder.Entity<TicketSystem.Models.Ticket> ()
                .HasKey (c => c.TicketId);
        }
        DbSet<TicketSystem.Models.Ticket> Tickets { get; set; }
    }
}