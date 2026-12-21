using System;
using System.Collections.Generic;
using LastMileTrackingSystem.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace LastMileTrackingSystem.Models.Context;

public partial class ApplicationDbContext : DbContext
{
    public ApplicationDbContext()
    {
    }

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Alert> Alerts { get; set; }

    public virtual DbSet<ChangeRequest> ChangeRequests { get; set; }

    public virtual DbSet<Courier> Couriers { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Delivery> Deliveries { get; set; }

    public virtual DbSet<Merchant> Merchants { get; set; }

    public virtual DbSet<StatusLog> StatusLogs { get; set; }

    public virtual DbSet<TrackingHistory> TrackingHistories { get; set; }

   
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Alert>(entity =>
        {
            entity.HasKey(e => e.AlertId).HasName("PK__Alert__EBB16A8DE34D1010");

            entity.Property(e => e.SentDate).HasDefaultValueSql("(getdate())");
            entity.Property(e => e.Status).HasDefaultValue("pending");

            entity.HasOne(d => d.Delivery).WithMany(p => p.Alerts)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_Alert_DeliveryId");
        });

        modelBuilder.Entity<ChangeRequest>(entity =>
        {
            entity.HasKey(e => e.RequestId).HasName("PK__ChangeRe__33A8517A46C59C35");

            entity.Property(e => e.RequestedDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Delivery).WithMany(p => p.ChangeRequests)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_ChangeRequest_DeliveryId");
        });

        modelBuilder.Entity<Courier>(entity =>
        {
            entity.HasKey(e => e.CourierId).HasName("PK__Courier__CDAE76D6D732AFC4");

            entity.Property(e => e.IsOnDuty).HasDefaultValue(false);

            entity.HasOne(d => d.Merchant).WithMany(p => p.Couriers).HasConstraintName("FK_Courier_MerchantId");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("PK__Customer__A4AE64D80BFA992A");
        });

        modelBuilder.Entity<Delivery>(entity =>
        {
            entity.HasKey(e => e.DeliveryId).HasName("PK__Delivery__626D8FCE45FE0096");

            entity.Property(e => e.JourneyStatus).HasDefaultValue("pending");
            entity.Property(e => e.OrderPlacedDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.AssignedCourier).WithMany(p => p.Deliveries).HasConstraintName("FK_Delivery_AssignedCourierId");

            entity.HasOne(d => d.Customer).WithMany(p => p.Deliveries).HasConstraintName("FK_Delivery_CustomerId");

            entity.HasOne(d => d.Merchant).WithMany(p => p.Deliveries).HasConstraintName("FK_Delivery_MerchantId");
        });

        modelBuilder.Entity<Merchant>(entity =>
        {
            entity.HasKey(e => e.MerchantId).HasName("PK__Merchant__04416543696CDFC1");
        });

        modelBuilder.Entity<StatusLog>(entity =>
        {
            entity.HasKey(e => e.LogId).HasName("PK__StatusLo__5E5486481FB70EA8");

            entity.Property(e => e.ChangedDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Delivery).WithMany(p => p.StatusLogs)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_StatusLog_DeliveryId");
        });

        modelBuilder.Entity<TrackingHistory>(entity =>
        {
            entity.HasKey(e => e.TrackId).HasName("PK__Tracking__7A74F8E0B0834558");

            entity.Property(e => e.RecordedDate).HasDefaultValueSql("(getdate())");

            entity.HasOne(d => d.Courier).WithMany(p => p.TrackingHistories).HasConstraintName("FK_TrackingHistory_CourierId");

            entity.HasOne(d => d.Delivery).WithMany(p => p.TrackingHistories)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_TrackingHistory_DeliveryId");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
