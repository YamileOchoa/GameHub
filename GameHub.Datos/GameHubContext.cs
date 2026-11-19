using GameHub.Entidades;
using Microsoft.EntityFrameworkCore;

namespace GameHub.Datos;

/// <summary>
/// DbContext generado con Scaffold (base de datos primero, opción --no-onconfiguring:
/// la cadena de conexión se configura en Program.cs, nunca dentro de esta clase).
/// </summary>
public partial class GameHubContext : DbContext
{
    public GameHubContext()
    {
    }

    public GameHubContext(DbContextOptions<GameHubContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Estudio> Estudios { get; set; }

    public virtual DbSet<Videojuego> Videojuegos { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Estudio>(entity =>
        {
            entity.ToTable("Estudio");

            entity.HasKey(e => e.Id).HasName("PK_Estudio");

            entity.HasIndex(e => e.Nombre, "UQ_Estudio_Nombre").IsUnique();

            entity.Property(e => e.Nombre).HasMaxLength(100);
            entity.Property(e => e.Pais).HasMaxLength(60);
            entity.Property(e => e.SitioWeb).HasMaxLength(200);
        });

       
        modelBuilder.Entity<Usuario>(e =>
        {
            e.ToTable("Usuarios");
            e.HasKey(u => u.Id);
            e.HasIndex(u => u.Correo).IsUnique();
            e.Property(u => u.Correo).HasMaxLength(150);
            e.Property(u => u.ClaveHash).HasMaxLength(100);
            e.Property(u => u.Rol).HasMaxLength(30);
        });

        modelBuilder.Entity<Videojuego>(entity =>
        {
            entity.ToTable("Videojuego");

            entity.HasKey(e => e.Id).HasName("PK_Videojuego");

            entity.HasIndex(e => new { e.EstudioId, e.Titulo, e.Plataforma }, "UQ_Videojuego_Estudio_Titulo_Plataforma").IsUnique();

            entity.Property(e => e.Titulo).HasMaxLength(150);
            entity.Property(e => e.Genero).HasMaxLength(50);
            entity.Property(e => e.Plataforma).HasMaxLength(50);
            entity.Property(e => e.Clasificacion).HasMaxLength(10);
            entity.Property(e => e.Precio).HasColumnType("decimal(10, 2)");

            entity.HasOne(d => d.Estudio).WithMany(p => p.Videojuegos)
                .HasForeignKey(d => d.EstudioId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Videojuego_Estudio");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
