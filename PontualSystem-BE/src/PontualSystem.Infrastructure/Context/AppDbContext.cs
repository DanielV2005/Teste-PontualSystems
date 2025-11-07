using System.Reflection;
using Microsoft.EntityFrameworkCore;
using PontualSystem.Domain.Entities;

namespace PontualSystem.Infrastructure.Context;

public class AppDbContext : DbContext
{
    public DbSet<Cliente> Clientes { get; set; }
    
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
    }
}