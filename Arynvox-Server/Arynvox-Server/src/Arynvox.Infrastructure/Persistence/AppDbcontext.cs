using Microsoft.EntityFrameworkCore;

namespace Arynvox.src.Arynvox.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) 
        : base(options)
    {
        
    }
}