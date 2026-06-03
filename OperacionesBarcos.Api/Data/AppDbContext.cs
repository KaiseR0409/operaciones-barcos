using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using OperacionesBarcos.Api.Models;

namespace OperacionesBarcos.Api.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Bodega> Bodegas { get; set; }

    public virtual DbSet<Formulario> Formularios { get; set; }

    public virtual DbSet<Nave> Naves { get; set; }

    public virtual DbSet<Operacion> Operacion { get; set; }

    public virtual DbSet<TiposOperacion> TiposOperacion { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=localhost;Database=naves-reloncavi;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Bodega>(entity =>
        {
            entity.HasKey(e => e.IdBodega).HasName("PK__bodegas__6B4E4970E03D7357");

            entity.ToTable("bodega");

            entity.HasIndex(e => new { e.IdNave, e.Nombre }, "uq_bodega_por_nave").IsUnique();

            entity.Property(e => e.IdBodega).HasColumnName("id_bodega");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.CargaActual)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("carga_actual");
            entity.Property(e => e.CargaMaxima)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("carga_maxima");
            entity.Property(e => e.IdNave).HasColumnName("id_nave");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");

            entity.HasOne(d => d.IdNaveNavigation).WithMany(p => p.Bodegas)
                .HasForeignKey(d => d.IdNave)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_bodegas_naves");
        });

        modelBuilder.Entity<Formulario>(entity =>
        {
            entity.HasKey(e => e.IdFormulario).HasName("PK__formular__05B111FD94539377");

            entity.ToTable("formulario");

            entity.Property(e => e.IdFormulario).HasColumnName("id_formulario");
            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .HasDefaultValue("Abierto")
                .HasColumnName("estado");
            entity.Property(e => e.Fecha)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("fecha");
            entity.Property(e => e.IdNave).HasColumnName("id_nave");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.Observaciones).HasColumnName("observaciones");

            entity.HasOne(d => d.IdNaveNavigation).WithMany(p => p.Formularios)
                .HasForeignKey(d => d.IdNave)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_formularios_naves");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Formularios)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("fk_formularios_usuarios");
        });

        modelBuilder.Entity<Nave>(entity =>
        {
            entity.HasKey(e => e.IdNave).HasName("PK__naves__35A7535AC1364FEB");

            entity.ToTable("nave");

            entity.HasIndex(e => e.NViaje, "UQ__naves__40228D084AA9CF08").IsUnique();

            entity.Property(e => e.IdNave).HasColumnName("id_nave");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .HasDefaultValue("Activo")
                .HasColumnName("estado");
            entity.Property(e => e.Nombre)
                .HasMaxLength(150)
                .HasColumnName("nombre");
            entity.Property(e => e.NViaje)
                .HasMaxLength(50)
                .HasColumnName("n_viaje");
            entity.Property(e => e.TipoCarga)
                .HasMaxLength(100)
                .HasColumnName("tipo_carga");
            entity.Property(e => e.TonelajeMaximo)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("tonelaje_maximo");
        });

        modelBuilder.Entity<Operacion>(entity =>
        {
            entity.HasKey(e => e.IdOperacion).HasName("PK__operacio__AC60F426B4891ACA");

            entity.ToTable("operacion");

            entity.Property(e => e.IdOperacion).HasColumnName("id_operacion");
            entity.Property(e => e.FechaOperacion)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("fecha_operacion");
            entity.Property(e => e.IdBodega).HasColumnName("id_bodega");
            entity.Property(e => e.IdFormulario).HasColumnName("id_formulario");
            entity.Property(e => e.IdNave).HasColumnName("id_nave");
            entity.Property(e => e.IdTipoOperacion).HasColumnName("id_tipo_operacion");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.Observaciones).HasColumnName("observaciones");
            entity.Property(e => e.Turno)
                .HasMaxLength(50)
                .HasColumnName("turno");
            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .HasDefaultValue("En Progreso")
                .HasColumnName("estado");
            entity.Property(e => e.Tonelaje)
                .HasColumnType("decimal(12, 2)")
                .HasColumnName("tonelaje");

            entity.HasOne(d => d.IdBodegaNavigation).WithMany(p => p.Operacions)
                .HasForeignKey(d => d.IdBodega)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_operaciones_bodegas");

            entity.HasOne(d => d.IdFormularioNavigation).WithMany(p => p.Operacions)
                .HasForeignKey(d => d.IdFormulario)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_operaciones_formularios");

            entity.HasOne(d => d.IdNaveNavigation).WithMany(p => p.Operacions)
                .HasForeignKey(d => d.IdNave)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_operaciones_naves");

            entity.HasOne(d => d.IdTipoOperacionNavigation).WithMany(p => p.Operacions)
                .HasForeignKey(d => d.IdTipoOperacion)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_operaciones_tipos");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Operacions)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("fk_operaciones_usuarios");
        });

        modelBuilder.Entity<TiposOperacion>(entity =>
        {
            entity.HasKey(e => e.IdTipoOperacion).HasName("PK__tipos_op__8AB1EA7890B43FBE");

            entity.ToTable("tipos_operacion");

            entity.HasIndex(e => e.Nombre, "UQ__tipos_op__72AFBCC6345DCAF4").IsUnique();

            entity.Property(e => e.IdTipoOperacion).HasColumnName("id_tipo_operacion");
            entity.Property(e => e.Descripcion)
                .HasMaxLength(200)
                .HasColumnName("descripcion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(50)
                .HasColumnName("nombre");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.IdUsuario).HasName("PK__usuarios__4E3E04AD03A18F90");

            entity.ToTable("usuario");

            entity.HasIndex(e => e.Email, "UQ__usuarios__AB6E61648216C26C").IsUnique();

            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.Activo)
                .HasDefaultValue(true)
                .HasColumnName("activo");
            entity.Property(e => e.Email)
                .HasMaxLength(150)
                .HasColumnName("email");
            entity.Property(e => e.FechaCreacion)
                .HasDefaultValueSql("(sysdatetime())")
                .HasColumnName("fecha_creacion");
            entity.Property(e => e.Nombre)
                .HasMaxLength(150)
                .HasColumnName("nombre");
            entity.Property(e => e.password)
                .HasMaxLength(255)
                .HasColumnName("password");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
