using Microsoft.EntityFrameworkCore;
using MVC_FUTURE_ME_DZ.Models;

namespace MVC_FUTURE_ME_DZ.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {

        }

        public DbSet<Message> Messages { get; set; }
    }
}
