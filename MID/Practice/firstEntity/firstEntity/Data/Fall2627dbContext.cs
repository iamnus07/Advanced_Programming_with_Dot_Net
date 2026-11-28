using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using firstEntity.Data.Entities;

namespace firstEntity.Data;

public partial class Fall2627dbContext : DbContext
{
    public Fall2627dbContext()
    {
    }

    public Fall2627dbContext(DbContextOptions<Fall2627dbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Major> Majors { get; set; }

    public virtual DbSet<TestTable> TestTables { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=Fall2627dbContext");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.RiderId);

            entity.ToTable("Department");

            entity.Property(e => e.RiderId).HasDefaultValue(1);
            entity.Property(e => e.RiderName).HasMaxLength(250);
        });

        modelBuilder.Entity<Major>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("major");

            entity.Property(e => e.Title).HasMaxLength(250);
            entity.Property(e => e.TotalCredit).HasColumnType("decimal(18, 2)");
            entity.Property(e => e.TotalTiutionFee).HasColumnType("decimal(18, 2)");
        });

        modelBuilder.Entity<TestTable>(entity =>
        {
            entity.ToTable("test_table");

            entity.Property(e => e.Id).HasColumnName("ID");
            entity.Property(e => e.Name).HasMaxLength(250);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
