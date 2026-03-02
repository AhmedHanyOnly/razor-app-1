using Microsoft.EntityFrameworkCore;

namespace razor_app_1.Models
{
    public class WirdeContext : DbContext
    {
        public WirdeContext(DbContextOptions<WirdeContext> options) : base(options)
        {
        }
        public DbSet<Product> Products { get; set; }
    }
}
