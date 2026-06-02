using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace Exam17.Models;

public partial class AMakarovExam3Context : DbContext
{
    public AMakarovExam3Context()
    {
    }

    public AMakarovExam3Context(DbContextOptions<AMakarovExam3Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Category> Categories { get; set; }

    public virtual DbSet<Client> Clients { get; set; }

    public virtual DbSet<Destrebioter> Destrebioters { get; set; }

    public virtual DbSet<Manufactuer> Manufactuers { get; set; }

    public virtual DbSet<MeasurementUnit> MeasurementUnits { get; set; }

    public virtual DbSet<Order> Orders { get; set; }

    public virtual DbSet<OrderStatus> OrderStatuses { get; set; }

    public virtual DbSet<OrderTovar> OrderTovars { get; set; }

    public virtual DbSet<RecivePoint> RecivePoints { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Tovar> Tovars { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=85.239.57.125;username=a_makarov;password=Password123!;database=a_makarov_exam3", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.45-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Category");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(45)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Client>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Client");

            entity.HasIndex(e => e.RoleId, "fk_client_role_idx");

            entity.Property(e => e.Id)
                .ValueGeneratedNever()
                .HasColumnName("id");
            entity.Property(e => e.Email)
                .HasMaxLength(45)
                .HasColumnName("email");
            entity.Property(e => e.Fio)
                .HasMaxLength(45)
                .HasColumnName("fio");
            entity.Property(e => e.Login)
                .HasMaxLength(45)
                .HasColumnName("login");
            entity.Property(e => e.Password)
                .HasMaxLength(45)
                .HasColumnName("password");
            entity.Property(e => e.PhoneNumber)
                .HasMaxLength(45)
                .HasColumnName("phoneNumber");
            entity.Property(e => e.RoleId).HasColumnName("roleId");

            entity.HasOne(d => d.Role).WithMany(p => p.Clients)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("fk_client_role");
        });

        modelBuilder.Entity<Destrebioter>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Destrebioter");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(45)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Manufactuer>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Manufactuer");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(45)
                .HasColumnName("name");
        });

        modelBuilder.Entity<MeasurementUnit>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("MeasurementUnit");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(45)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Order>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Order");

            entity.HasIndex(e => e.ClientId, "fk_order_client_idx");

            entity.HasIndex(e => e.RecivePointId, "fk_order_recivePointId_idx");

            entity.HasIndex(e => e.StatusId, "fk_order_status_idx");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Articul)
                .HasMaxLength(12)
                .HasColumnName("articul");
            entity.Property(e => e.ClientId).HasColumnName("clientId");
            entity.Property(e => e.DateOfDelivery).HasColumnName("dateOfDelivery");
            entity.Property(e => e.DateOfOrder).HasColumnName("dateOfOrder");
            entity.Property(e => e.RecivePointId).HasColumnName("recivePointId");
            entity.Property(e => e.StatusId).HasColumnName("statusId");

            entity.HasOne(d => d.Client).WithMany(p => p.Orders)
                .HasForeignKey(d => d.ClientId)
                .HasConstraintName("fk_order_client");

            entity.HasOne(d => d.RecivePoint).WithMany(p => p.Orders)
                .HasForeignKey(d => d.RecivePointId)
                .HasConstraintName("fk_order_recivePoint");

            entity.HasOne(d => d.Status).WithMany(p => p.Orders)
                .HasForeignKey(d => d.StatusId)
                .HasConstraintName("fk_order_status");
        });

        modelBuilder.Entity<OrderStatus>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("OrderStatus");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(45)
                .HasColumnName("name");
        });

        modelBuilder.Entity<OrderTovar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("OrderTovar");

            entity.HasIndex(e => e.IdOrder, "fk_orderTovar_order_idx");

            entity.HasIndex(e => e.IdTovar, "fk_orderTovar_tovar_idx");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Amount).HasColumnName("amount");
            entity.Property(e => e.IdOrder).HasColumnName("idOrder");
            entity.Property(e => e.IdTovar).HasColumnName("idTovar");

            entity.HasOne(d => d.IdOrderNavigation).WithMany(p => p.OrderTovars)
                .HasForeignKey(d => d.IdOrder)
                .HasConstraintName("fk_orderTovar_order");

            entity.HasOne(d => d.IdTovarNavigation).WithMany(p => p.OrderTovars)
                .HasForeignKey(d => d.IdTovar)
                .HasConstraintName("fk_orderTovar_tovar");
        });

        modelBuilder.Entity<RecivePoint>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("RecivePoint");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Address)
                .HasMaxLength(128)
                .HasColumnName("address");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Role");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(45)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Tovar>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PRIMARY");

            entity.ToTable("Tovar");

            entity.HasIndex(e => e.CategoryId, "fk_tovar_category_idx");

            entity.HasIndex(e => e.DestrebioterId, "fk_tovar_destrebioter_idx");

            entity.HasIndex(e => e.ManufactuerId, "fk_tovar_manufactuer_idx");

            entity.HasIndex(e => e.MeasurmentUnitId, "fk_tovar_measurementUnit_idx");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Amount).HasColumnName("amount");
            entity.Property(e => e.Articul)
                .HasMaxLength(45)
                .HasColumnName("articul");
            entity.Property(e => e.CategoryId).HasColumnName("categoryId");
            entity.Property(e => e.Description)
                .HasMaxLength(45)
                .HasColumnName("description");
            entity.Property(e => e.DestrebioterId).HasColumnName("destrebioterId");
            entity.Property(e => e.Discount)
                .HasPrecision(10, 2)
                .HasColumnName("discount");
            entity.Property(e => e.ManufactuerId).HasColumnName("manufactuerId");
            entity.Property(e => e.MeasurmentUnitId).HasColumnName("measurmentUnitId");
            entity.Property(e => e.Name)
                .HasMaxLength(45)
                .HasColumnName("name");
            entity.Property(e => e.NameOfPhoto).HasColumnName("nameOfPhoto");
            entity.Property(e => e.Price)
                .HasPrecision(10, 2)
                .HasColumnName("price");
            entity.Property(e => e.Tovarcol).HasMaxLength(45);

            entity.HasOne(d => d.Category).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.CategoryId)
                .HasConstraintName("fk_tovar_category");

            entity.HasOne(d => d.Destrebioter).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.DestrebioterId)
                .HasConstraintName("fk_tovar_destrebioter");

            entity.HasOne(d => d.Manufactuer).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.ManufactuerId)
                .HasConstraintName("fk_tovar_manufactuer");

            entity.HasOne(d => d.MeasurmentUnit).WithMany(p => p.Tovars)
                .HasForeignKey(d => d.MeasurmentUnitId)
                .HasConstraintName("fk_tovar_measurementUnit");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
