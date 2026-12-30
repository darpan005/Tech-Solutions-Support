
using System.Numerics;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TechSolutionsSupport.API.Models;

namespace TechSolutionsSupport.API.Data;

public class AppDbContext : IdentityDbContext<
    ApplicationUser,
    IdentityRole<Guid>,
    Guid>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Ticket> Tickets {get; set;}
    public DbSet<TicketNote> TicketNotes {get; set;}
    public DbSet<TicketMessage> TicketMessages {get; set;}
    public DbSet<TicketAttachment> TicketAttachments { get; set; }
    public DbSet<TicketHistory> TicketHistories{get; set;}

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        //Ticket Indexing

        builder.Entity<Ticket>()
            .HasIndex(t => t.CustomerId);

        builder.Entity<Ticket>()
            .HasIndex(t => t.AssignedAgentId);

        builder.Entity<Ticket>()
            .HasIndex(t => t.Status);

        builder.Entity<Ticket>()
            .HasIndex(t => t.Priority);

        builder.Entity<Ticket>()
            .HasIndex(t => t.CreatedAt);
    }
}
