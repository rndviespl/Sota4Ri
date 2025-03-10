using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;
using Sota4Ri.Models;

namespace Sota4Ri.Data;

public partial class ApplicationContext : DbContext
{
    public ApplicationContext()
    {
    }

    public ApplicationContext(DbContextOptions<ApplicationContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Office> Offices { get; set; }

    public virtual DbSet<PositionAtWork> PositionAtWorks { get; set; }

    public virtual DbSet<TypePosition> TypePositions { get; set; }

    public virtual DbSet<WorkShift> WorkShifts { get; set; }

    public virtual DbSet<Worker> Workers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("data source=127.0.0.1;uid=vitayo;pwd=vitayodev;database=ibk", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.41-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Office>(entity =>
        {
            entity.HasKey(e => e.OfficeId).HasName("PRIMARY");

            entity.ToTable("offices");

            entity.Property(e => e.OfficeId).HasColumnName("office_id");
            entity.Property(e => e.Address).HasColumnName("address");
            entity.Property(e => e.OfficeNum).HasColumnName("office_num");
            entity.Property(e => e.Town).HasColumnName("town");
            entity.Property(e => e.WorkersCount).HasColumnName("workers_count");
        });

        modelBuilder.Entity<PositionAtWork>(entity =>
        {
            entity.HasKey(e => e.PositionId).HasName("PRIMARY");

            entity.ToTable("position_at_works");

            entity.HasIndex(e => e.TypeId, "fk_position_at_works_type_positions1_idx");

            entity.Property(e => e.PositionId).HasColumnName("position_id");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.SalaryPerMonth)
                .HasPrecision(8, 3)
                .HasColumnName("salary_per_month");
            entity.Property(e => e.TypeId).HasColumnName("type_id");

            entity.HasOne(d => d.Type).WithMany(p => p.PositionAtWorks)
                .HasForeignKey(d => d.TypeId)
                .HasConstraintName("fk_position_at_works_type_positions1");
        });

        modelBuilder.Entity<TypePosition>(entity =>
        {
            entity.HasKey(e => e.TypeId).HasName("PRIMARY");

            entity.ToTable("type_positions");

            entity.Property(e => e.TypeId).HasColumnName("type_id");
            entity.Property(e => e.Name).HasColumnName("name");
        });

        modelBuilder.Entity<WorkShift>(entity =>
        {
            entity.HasKey(e => e.WorkShiftId).HasName("PRIMARY");

            entity.ToTable("work_shifts");

            entity.HasIndex(e => e.WorkerId, "IX_WorkShifts_WorkerId");

            entity.Property(e => e.DescriptionManualEntry).HasColumnName("description_manual_entry");
            entity.Property(e => e.EndShift)
                .HasMaxLength(6)
                .HasColumnName("end_shift");
            entity.Property(e => e.IsCompleted).HasColumnName("is_completed");
            entity.Property(e => e.IsStarted).HasColumnName("is_started");
            entity.Property(e => e.ScheduledEndShift)
                .HasMaxLength(6)
                .HasColumnName("scheduled_end_shift");
            entity.Property(e => e.ScheduledStartShift)
                .HasMaxLength(6)
                .HasColumnName("scheduled_start_shift");
            entity.Property(e => e.StartShift)
                .HasMaxLength(6)
                .HasColumnName("start_shift");
            entity.Property(e => e.WorkerId).HasColumnName("worker_id");
        });

        modelBuilder.Entity<Worker>(entity =>
        {
            entity.HasKey(e => new { e.WorkerId, e.OfficeId })
                .HasName("PRIMARY")
                .HasAnnotation("MySql:IndexPrefixLength", new[] { 0, 0 });

            entity.ToTable("worker");

            entity.HasIndex(e => e.OfficeId, "IX_Worker_OfficesOfficeId");

            entity.HasIndex(e => e.PositionId, "IX_Worker_PositionId");

            entity.Property(e => e.WorkerId)
                .ValueGeneratedOnAdd()
                .HasColumnName("worker_id");
            entity.Property(e => e.OfficeId).HasColumnName("office_id");
            entity.Property(e => e.EndDate)
                .HasMaxLength(6)
                .HasColumnName("end_date");
            entity.Property(e => e.Name).HasColumnName("name");
            entity.Property(e => e.Patronymic).HasColumnName("patronymic");
            entity.Property(e => e.PositionId).HasColumnName("position_id");
            entity.Property(e => e.StartDate)
                .HasMaxLength(6)
                .HasColumnName("start_date");
            entity.Property(e => e.Surname).HasColumnName("surname");

            entity.HasOne(d => d.Office).WithMany(p => p.Workers)
                .HasForeignKey(d => d.OfficeId)
                .HasConstraintName("FK_Worker_Offices_OfficesOfficeId");

            entity.HasOne(d => d.Position).WithMany(p => p.Workers)
                .HasForeignKey(d => d.PositionId)
                .HasConstraintName("FK_Worker_PositionAtWorks_PositionId");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
