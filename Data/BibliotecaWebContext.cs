using BibliotecaWeb.Areas.Identity.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BibliotecaWeb.Models;
namespace BibliotecaWeb.Data;
public class BibliotecaWebContext : IdentityDbContext<BibliotecaWebUser>
{
    public BibliotecaWebContext(DbContextOptions<BibliotecaWebContext> options)
    : base(options)
    {
    }

    public DbSet<Usuario> Usuarios { get; set; } = default!;
    public DbSet<Autor> Autores { get; set; } = default!;
    public DbSet<Categoria> Categorias { get; set; } = default!;
    public DbSet<Libro> Libros { get; set; } = default!;
    public DbSet<Ejemplar> Ejemplares { get; set; } = default!;
    public DbSet<Prestamo> Prestamos { get; set; } = default!;
    public DbSet<Devolucion> Devoluciones { get; set; } = default!;
    public DbSet<Reserva> Reservas { get; set; } = default!;
    public DbSet<Multa> Multas { get; set; } = default!;

    public DbSet<Bitacora> Bitacoras { get; set; }


    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Mapeo explícito de la entidad Usuario a la tabla SQL
        builder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuarios");
            entity.HasKey(e => e.UsuarioID);
            entity.Property(e => e.Nombre)
            .HasMaxLength(100)
           .IsRequired();
            entity.Property(e => e.Apellido)
            .HasMaxLength(100)
           .IsRequired();
            entity.Property(e => e.FechaNacimiento)
            .HasColumnType("date");
            entity.Property(e => e.Email)
            .HasMaxLength(100);
            entity.Property(e => e.Telefono)
            .HasMaxLength(20);

            // Respeta el DEFAULT GETDATE() del CREATE TABLE
            entity.Property(e => e.FechaRegistro)
            .HasColumnType("datetime")
           .HasDefaultValueSql("GETDATE()");
        });

        // ===== Autores =====

        builder.Entity<Autor>(e =>
        {
            e.ToTable("Autores");
            e.HasKey(x => x.AutorID);
            e.Property(x => x.Nombre).HasMaxLength(100).IsRequired();
            e.Property(x => x.Apellido).HasMaxLength(100).IsRequired();
        });

        // ===== Categorias =====
        builder.Entity<Categoria>(e =>
        {
            e.ToTable("Categorias");
            e.HasKey(x => x.CategoriaID);
            e.Property(x => x.Nombre).HasMaxLength(50).IsRequired();
        });

        // ===== Libros =====
        builder.Entity<Libro>(e =>
        {
            e.ToTable("Libros");
            e.HasKey(x => x.LibroID);
            e.Property(x => x.Titulo).HasMaxLength(200).IsRequired();
            e.Property(x => x.ISBN).HasMaxLength(20);
            e.Property(x => x.FechaPublicacion).HasColumnType("date");

            // FK Autor (requerido)
            e.HasOne(x => x.Autor)
                .WithMany(a => a.Libros)
                .HasForeignKey(x => x.AutorID)
                .OnDelete(DeleteBehavior.Restrict);

            // FK Categoria (opcional)
            e.HasOne(x => x.Categoria)
                .WithMany(c => c.Libros)
                .HasForeignKey(x => x.CategoriaID)
                .OnDelete(DeleteBehavior.SetNull);

            // Índices opcionales
            e.HasIndex(x => x.ISBN).HasDatabaseName("IX_Libros_ISBN");
            // e.HasIndex(x => x.ISBN).IsUnique(); // si decides forzar ISBN único
        });

        // ===== Ejemplares =====
        builder.Entity<Ejemplar>(e =>
        {
            e.ToTable("Ejemplares");
            e.HasKey(x => x.EjemplarID);
            e.Property(x => x.CodigoEjemplar).HasMaxLength(50).IsRequired();
            e.Property(x => x.Estado).HasMaxLength(50).HasDefaultValue("Disponible");
            e.Property(x => x.FechaAdquisicion).HasColumnType("date");

            e.HasOne(x => x.Libro)
                .WithMany(l => l.Ejemplares)
                .HasForeignKey(x => x.LibroID)
                .OnDelete(DeleteBehavior.Cascade);

            // Índices / unicidad
            e.HasIndex(x => x.CodigoEjemplar).IsUnique();
            // Alternativa por libro:
            // e.HasIndex(x => new { x.LibroID, x.CodigoEjemplar }).IsUnique();
        });

        // ===== Prestamos =====
        builder.Entity<Prestamo>(e =>
        {
            e.ToTable("Prestamos");
            e.HasKey(x => x.PrestamoID);
            e.Property(x => x.FechaPrestamo).HasColumnType("datetime")
                .HasDefaultValueSql("GETDATE()");
            e.Property(x => x.FechaDevolucionEstimada).HasColumnType("date");
            e.Property(x => x.FechaDevolucionReal).HasColumnType("date");

            e.HasOne(x => x.Usuario)
                .WithMany() // si luego agregas nav: Usuario.Prestamos, cámbialo a .WithMany(u => u.Prestamos)
                .HasForeignKey(x => x.UsuarioID)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Ejemplar)
                .WithMany()
                .HasForeignKey(x => x.EjemplarID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ===== Devoluciones =====
        builder.Entity<Devolucion>(e =>
        {
            e.ToTable("Devoluciones");
            e.HasKey(x => x.DevolucionID);
            e.Property(x => x.FechaDevolucion).HasColumnType("date").IsRequired();
            e.Property(x => x.Observaciones).HasMaxLength(200);

            e.HasOne(x => x.Prestamo)
                .WithMany() // si luego agregas Prestamo.Devoluciones, cámbialo a .WithMany(p => p.Devoluciones)
                .HasForeignKey(x => x.PrestamoID)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // ===== Reservas =====
        builder.Entity<Reserva>(e =>
        {
            e.ToTable("Reservas");
            e.HasKey(x => x.ReservaID);
            e.Property(x => x.FechaReserva).HasColumnType("datetime").IsRequired();
            e.Property(x => x.FechaLimite).HasColumnType("date");

            e.HasOne(x => x.Usuario)
                .WithMany() // si luego agregas Usuario.Reservas, cámbialo a .WithMany(u => u.Reservas)
                .HasForeignKey(x => x.UsuarioID)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Ejemplar)
                .WithMany() // si luego agregas Ejemplar.Reservas, cámbialo a .WithMany(e => e.Reservas)
                .HasForeignKey(x => x.EjemplarID)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // ===== Multas =====
        builder.Entity<Multa>(e =>
        {
            e.ToTable("Multas");
            e.HasKey(x => x.MultaID);
            e.Property(x => x.Monto).HasColumnType("decimal(10,2)").IsRequired();
            e.Property(x => x.Motivo).HasMaxLength(200);
            e.Property(x => x.FechaRegistro).HasColumnType("date").IsRequired();

            e.HasOne(x => x.Usuario)
                .WithMany() // si luego agregas Usuario.Multas, cámbialo a .WithMany(u => u.Multas)
                .HasForeignKey(x => x.UsuarioID)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Prestamo)
                .WithMany() // si luego agregas Prestamo.Multas, cámbialo a .WithMany(p => p.Multas)
                .HasForeignKey(x => x.PrestamoID)
                .OnDelete(DeleteBehavior.Restrict);
        });

    }




}
