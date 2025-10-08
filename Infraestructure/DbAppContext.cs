using API_Paises2.Models;
using Microsoft.EntityFrameworkCore;

namespace API_Paises2.Infraestructure;

public class DbAppContext : DbContext
{
    public DbAppContext(DbContextOptions<DbAppContext> options) : base(options)
    {
        
    }

    public DbSet<Country>  Countries { get; set; }
}