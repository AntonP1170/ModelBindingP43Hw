using Microsoft.EntityFrameworkCore;
using ModelBindingHw.Models;

namespace ModelBindingHw.Repository;

public class AppDbContext:DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options):base(options)
    {
        
    }
    public DbSet<Order> Orders { get; set; }
}