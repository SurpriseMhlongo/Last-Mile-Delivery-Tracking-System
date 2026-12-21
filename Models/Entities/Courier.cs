using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LastMileTrackingSystem.Models.Entities;

[Table("Courier")]
public partial class Courier
{
    [Key]
    public int CourierId { get; set; }

    public int? MerchantId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? FirstName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? LastName { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Phone { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? PasswordHash { get; set; }

    [Column(TypeName = "decimal(10, 8)")]
    public decimal? CurrentLatitude { get; set; }

    [Column(TypeName = "decimal(11, 8)")]
    public decimal? CurrentLongitude { get; set; }

    public DateTime? LastLocationUpdatedAt { get; set; }

    public bool? IsOnDuty { get; set; }

    [InverseProperty("AssignedCourier")]
    public virtual ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();

    [ForeignKey("MerchantId")]
    [InverseProperty("Couriers")]
    public virtual Merchant? Merchant { get; set; }

    [InverseProperty("Courier")]
    public virtual ICollection<TrackingHistory> TrackingHistories { get; set; } = new List<TrackingHistory>();
}
