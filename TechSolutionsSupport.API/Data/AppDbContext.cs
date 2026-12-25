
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
}
