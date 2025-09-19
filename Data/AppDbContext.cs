using Microsoft.EntityFrameworkCore;
using SupportTicketAPI.Models.Ticket;
using SupportTicketAPI.Models.User;

namespace SupportTicketAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Ticket> Ticket { get; set; }
        public DbSet<User> User { get; set; }
    }
}
