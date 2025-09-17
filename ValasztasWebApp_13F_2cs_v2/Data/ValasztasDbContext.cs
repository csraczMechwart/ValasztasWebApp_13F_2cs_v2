using Microsoft.EntityFrameworkCore;
using ValasztasWebApp_13F_2cs_v2.Models;

namespace ValasztasWebApp_13F_2cs_v2.Data
{
    public class ValasztasDbContext : DbContext
    {
        public ValasztasDbContext(DbContextOptions<ValasztasDbContext> options) : base(options)
        {
            
        }

        public DbSet<Jelolt> Jeloltek { get; set; }
    }
}
