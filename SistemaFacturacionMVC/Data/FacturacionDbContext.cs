using Microsoft.EntityFrameworkCore;
using SistemaFacturacionMVC.Models;

namespace SistemaFacturacionMVC.Data;

public class FacturacionDbContext : DbContext
{
    public FacturacionDbContext(DbContextOptions<FacturacionDbContext> options)
        : base(options)
    {
    }

    public DbSet<Tblempleado> Tblempleados => Set<Tblempleado>();
    public DbSet<Tblcliente> Tblclientes => Set<Tblcliente>();
    public DbSet<Tblproducto> Tblproductos => Set<Tblproducto>();
    public DbSet<Tblcategoria> Tblcategorias => Set<Tblcategoria>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Tblproducto>()
            .HasOne(p => p.Categoria)
            .WithMany(c => c.Productos)
            .HasForeignKey(p => p.IdCategoria)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
