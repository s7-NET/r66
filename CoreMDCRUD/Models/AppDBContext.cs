using Microsoft.EntityFrameworkCore;

namespace CoreMDCRUD.Models
{
    public class AppDBContext:DbContext

    {
        public AppDBContext(DbContextOptions<AppDBContext>options):base(options)
        
        {
        
        }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
    }
}
