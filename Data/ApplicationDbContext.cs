using Microsoft.EntityFrameworkCore;
using Ticket_Management_API.Entities;
using Ticket_Management_API.Models;

namespace Ticket_Management_API.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<TicketComment> TicketComments { get; set; }
        public DbSet<TicketStatusHistory> TicketStatusHistories { get; set; }
        public DbSet<Users>Users { get; set; }

    
       

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Users>()
                .HasIndex(x => x.Email)
                .IsUnique();

            modelBuilder.Entity<Category>()
                .HasIndex(x => x.Name)
                .IsUnique();

            modelBuilder.Entity<Ticket>()
                .HasIndex(x => x.TicketNo)
                .IsUnique();

            modelBuilder.Entity<Ticket>()
                .HasOne(x => x.Category)
                .WithMany(x => x.Tickets)
                .HasForeignKey(x => x.CategoryId);

            modelBuilder.Entity<Ticket>()
                .HasOne(x => x.CreatedByUser)
                .WithMany(x => x.CreatedTickets)
                .HasForeignKey(x => x.CreatedByUserId);

            modelBuilder.Entity<Ticket>()
                .HasOne(x => x.AssignedAgent)
                .WithMany(x => x.AssignedTickets)
                .HasForeignKey(x => x.AssignedToAgentId)
                .IsRequired(false);

            modelBuilder.Entity<TicketComment>()
                .HasOne(x => x.CreatedByUser)
                .WithMany()
                .HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<TicketStatusHistory>()
                .HasOne(x => x.ChangedByUser)
                .WithMany()
                .HasForeignKey(x => x.ChangedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

        }

    }
}



