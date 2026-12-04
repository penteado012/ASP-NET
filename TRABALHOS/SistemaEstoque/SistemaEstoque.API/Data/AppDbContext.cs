using Microsoft.EntityFrameworkCore;
using SistemaEstoque.Dominio;

namespace SistemaEstoque.API.Data;

//Matheus Penteado - CB3031501
//Davi Leite Coelho - CB303142x

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Produto> Produtos => Set<Produto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuario");
            entity.HasKey(u => u.Id);
            entity.Property(u => u.Nome).HasMaxLength(120).IsRequired();
            entity.Property(u => u.Senha).HasMaxLength(255).IsRequired();
            entity.Property(u => u.Status).IsRequired();
        });

        modelBuilder.Entity<Produto>(entity =>
        {
            entity.ToTable("Produto");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Nome).HasMaxLength(120).IsRequired();
            entity.Property(p => p.Preco).IsRequired();
            entity.Property(p => p.Status).IsRequired();
            entity.Property(p => p.IdUsuarioCadastro).IsRequired();
            entity.Property(p => p.IdUsuarioUpdate);

            entity.HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(p => p.IdUsuarioCadastro)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne<Usuario>()
                .WithMany()
                .HasForeignKey(p => p.IdUsuarioUpdate)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}