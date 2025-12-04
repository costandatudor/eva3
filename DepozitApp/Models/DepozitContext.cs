using Microsoft.EntityFrameworkCore;

namespace DepozitApp.Models
{
    public class DepozitContext:DbContext
    {
        public DbSet<Product> Products { get; set; }
        public DepozitContext(DbContextOptions<DepozitContext> options) : base(options) { }
    }
}
