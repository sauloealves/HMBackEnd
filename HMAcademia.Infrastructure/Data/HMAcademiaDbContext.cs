using HMAcademia.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HMAcademia.Infrastructure.Data;

public class HMAcademiaDbContext : DbContext
{
    public HMAcademiaDbContext(DbContextOptions<HMAcademiaDbContext> options) : base(options) { }

    public DbSet<Aluno> Alunos { get; set; } = null!;
    public DbSet<Quadra> Quadras { get; set; } = null!;
    public DbSet<Reserva> Reservas { get; set; } = null!;
    public DbSet<Jogo> Jogos { get; set; } = null!;
    public DbSet<Torneio> Torneios { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Aluno Config
        modelBuilder.Entity<Aluno>().HasKey(a => a.Id);
        modelBuilder.Entity<Aluno>().HasIndex(a => a.Email).IsUnique();

        // Jogo Relacionamentos
        modelBuilder.Entity<Jogo>()
            .HasOne(j => j.Aluno1)
            .WithMany(a => a.JogosComoAluno1)
            .HasForeignKey(j => j.Aluno1Id)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Jogo>()
            .HasOne(j => j.Aluno2)
            .WithMany(a => a.JogosComoAluno2)
            .HasForeignKey(j => j.Aluno2Id)
            .OnDelete(DeleteBehavior.Restrict);

        // Reserva Relacionamentos
        modelBuilder.Entity<Reserva>()
            .HasOne(r => r.Aluno)
            .WithMany(a => a.Reservas)
            .HasForeignKey(r => r.AlunoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Reserva>()
            .HasOne(r => r.Quadra)
            .WithMany(q => q.Reservas)
            .HasForeignKey(r => r.QuadraId)
            .OnDelete(DeleteBehavior.Cascade);
            
        // Seed Quadras
        SeedQuadras(modelBuilder);
    }

    private void SeedQuadras(ModelBuilder builder)
    {
        builder.Entity<Quadra>().HasData(
            new Quadra { Id = Guid.Parse("11111111-1111-1111-1111-111111111111"), Nome = "Quadra 01 (Saibro)", Tipo = Domain.Enums.TipoQuadra.Saibro, ImagemUrl = "assets/images/quadra-saibro.jpg" },
            new Quadra { Id = Guid.Parse("22222222-2222-2222-2222-222222222222"), Nome = "Quadra 02 (Saibro)", Tipo = Domain.Enums.TipoQuadra.Saibro, ImagemUrl = "assets/images/quadra-saibro.jpg" },
            new Quadra { Id = Guid.Parse("33333333-3333-3333-3333-333333333333"), Nome = "Quadra 03 (Saibro)", Tipo = Domain.Enums.TipoQuadra.Saibro, ImagemUrl = "assets/images/quadra-saibro.jpg" },
            new Quadra { Id = Guid.Parse("44444444-4444-4444-4444-444444444444"), Nome = "Quadra 04 (Grama)", Tipo = Domain.Enums.TipoQuadra.Grama, ImagemUrl = "assets/images/quadra-grama.jpg" },
            new Quadra { Id = Guid.Parse("55555555-5555-5555-5555-555555555555"), Nome = "Quadra 05 (Piso Rápido)", Tipo = Domain.Enums.TipoQuadra.PisoRapido, ImagemUrl = "assets/images/quadra-dura.jpg" }
        );
    }
}
