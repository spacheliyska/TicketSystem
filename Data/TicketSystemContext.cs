using Microsoft.EntityFrameworkCore;

namespace TicketSystem.Data {
    public class TicketSystemContext : DbContext {
        public TicketSystemContext (
            DbContextOptions<TicketSystemContext> options) : base (options) {

        }
        protected override void OnModelCreating (ModelBuilder modelBuilder) {
            modelBuilder.Entity<TicketSystem.Models.Product> ()
                .HasKey (c => c.ProductId);

            modelBuilder.Entity<TicketSystem.Models.ProductCategory>()
                .HasKey(c => new { c.ProductId, c.CategoryId });
        }
        public DbSet<TicketSystem.Models.Product> Products { get; set; }
    }
}