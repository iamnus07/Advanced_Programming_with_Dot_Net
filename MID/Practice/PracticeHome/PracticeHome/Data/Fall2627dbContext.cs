using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using PracticeHome.Data.Entities;

namespace PracticeHome.Data;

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

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
