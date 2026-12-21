using Microsoft.EntityFrameworkCore;
using HospitalManagement.Entidades;

namespace HospitalManagement.Dados;

public class HospitalDbContext : DbContext
{
    public HospitalDbContext(
        DbContextOptions<HospitalDbContext> options
    ) : base(options)
    {
    }

    public DbSet<Paciente> Pacientes { get; set; }
    public DbSet<Especialidade> Especialidades { get; set; }
    public DbSet<Profissional> Profissionais { get; set; }
    public DbSet<Consulta> Consultas { get; set; }
    public DbSet<Atendimento> Atendimentos { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
{
    base.OnModelCreating(modelBuilder);

    modelBuilder.Entity<Paciente>(entity =>
    {
        entity.ToTable("PACIENTES");

        entity.HasKey(p => p.Id);

        entity.Property(p => p.Nome)
            .IsRequired()
            .HasMaxLength(150);

        entity.Property(p => p.Cpf)
            .IsRequired()
            .HasMaxLength(11);

        entity.HasIndex(p => p.Cpf)
            .IsUnique();

        entity.Property(p => p.DataNascimento)
            .IsRequired();

        entity.Property(p => p.Telefone)
            .HasMaxLength(20);
    });

    modelBuilder.Entity<Especialidade>(entity =>
{
    entity.ToTable("ESPECIALIDADES");

    entity.HasKey(e => e.Id);

    entity.Property(e => e.Nome)
        .IsRequired()
        .HasMaxLength(100);

    entity.HasIndex(e => e.Nome)
        .IsUnique();
});

modelBuilder.Entity<Profissional>(entity =>
{
    entity.ToTable("PROFISSIONAIS");

    entity.HasKey(p => p.Id);

    entity.Property(p => p.Nome)
        .IsRequired()
        .HasMaxLength(150);

    entity.Property(p => p.RegistroProfissional)
        .IsRequired()
        .HasMaxLength(30);

    entity.HasIndex(p => p.RegistroProfissional)
        .IsUnique();

    entity.HasOne(p => p.Especialidade)
        .WithMany()
        .HasForeignKey(p => p.EspecialidadeId)
        .OnDelete(DeleteBehavior.Restrict);
});
modelBuilder.Entity<Consulta>(entity =>
{
    entity.ToTable("CONSULTAS");

    entity.HasKey(c => c.Id);

    entity.Property(c => c.DataHora)
        .IsRequired();

    entity.Property(c => c.Status)
        .HasConversion<string>()
        .HasMaxLength(30)
        .IsRequired();

    entity.HasOne(c => c.Paciente)
        .WithMany()
        .HasForeignKey(c => c.PacienteId)
        .OnDelete(DeleteBehavior.Restrict);

    entity.HasOne(c => c.Profissional)
        .WithMany()
        .HasForeignKey(c => c.ProfissionalId)
        .OnDelete(DeleteBehavior.Restrict);

    entity.HasIndex(c => new
    {
        c.ProfissionalId,
        c.DataHora
    });
});
modelBuilder.Entity<Atendimento>(entity =>
{
    entity.ToTable("ATENDIMENTOS");

    entity.HasKey(a => a.Id);

    entity.HasOne(a => a.Consulta)
        .WithOne(c => c.Atendimento)
        .HasForeignKey<Atendimento>(a => a.ConsultaId)
        .OnDelete(DeleteBehavior.Restrict);
});

}
}
