using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace CRUD.Backend.Model;

public partial class SiteServersContext : DbContext
{
    public SiteServersContext()
    {
    }

    public SiteServersContext(DbContextOptions<SiteServersContext> options)
        : base(options)
    {
    }

    public virtual DbSet<SiteServerMarzo2026> SiteServerMarzo2026s { get; set; }

    public virtual DbSet<Ticket> Tickets { get; set; }

    

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<SiteServerMarzo2026>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("SiteServerMarzo2026");

            entity.Property(e => e.Eco).HasColumnType("numeric(18, 0)");
            entity.Property(e => e.Fecha).HasColumnType("datetime");
            entity.Property(e => e.Ingeniero)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Observacion1)
                .HasMaxLength(200)
                .IsUnicode(false)
                .HasColumnName("Observacion 1");
            entity.Property(e => e.Plaza)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Sucursal)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Ticket__3214EC07C31D031D");

            entity.ToTable("Ticket");

            entity.HasIndex(e => e.Eco, "UQ__Ticket__C1978916183B8B1D").IsUnique();

            entity.Property(e => e.Assignee)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Observations)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.OriginDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Problem)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Solution)
                .HasMaxLength(1)
                .IsUnicode(false);
            entity.Property(e => e.Store)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Validation)
                .HasMaxLength(1)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
