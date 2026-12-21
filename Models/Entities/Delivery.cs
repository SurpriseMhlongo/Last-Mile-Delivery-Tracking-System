using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LastMileTrackingSystem.Models.Entities;

[Table("Delivery")]
[Index("AssignedCourierId", Name = "IX_Delivery_AssignedCourierId")]
[Index("CustomerId", Name = "IX_Delivery_CustomerId")]
[Index("JourneyStatus", Name = "IX_Delivery_JourneyStatus")]
[Index("MerchantId", Name = "IX_Delivery_MerchantId")]
[Index("TrackingNumber", Name = "IX_Delivery_TrackingNumber")]
[Index("TrackingNumber", Name = "UQ__Delivery__784DB3D950848228", IsUnique = true)]
public partial class Delivery
{
    [Key]
    public int DeliveryId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? TrackingNumber { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DeliveryItemCategory { get; set; }

    public int? MerchantId { get; set; }

    public int? CustomerId { get; set; }

    public int? AssignedCourierId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? RecipientNames { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? RecipientPhone { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? RecipientEmail { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? DropOffStreet { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DropOffSurburb { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DropOffCity { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? DropOffPostalCode { get; set; }

    [Column(TypeName = "decimal(10, 8)")]
    public decimal? DropOffLatitude { get; set; }

    [Column(TypeName = "decimal(11, 8)")]
    public decimal? DropOffLongitude { get; set; }

    [StringLength(500)]
    public string? SpecialInstructions { get; set; }

    public DateOnly? RequestedDate { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? RequestedWindow { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? JourneyStatus { get; set; }

    public DateTime? OrderPlacedDate { get; set; }

    public DateTime? CollectedDate { get; set; }

    public DateTime? DepartedDate { get; set; }

    public DateTime? CompletedDate { get; set; }

    [Column("ETA")]
    public DateTime? Eta { get; set; }

    // NEW: Track if approaching notification has been sent (prevents duplicates)
    public bool? ApproachingNotified { get; set; } = false;

    [InverseProperty("Delivery")]
    public virtual ICollection<Alert> Alerts { get; set; } = new List<Alert>();

    [ForeignKey("AssignedCourierId")]
    [InverseProperty("Deliveries")]
    public virtual Courier? AssignedCourier { get; set; }

    [InverseProperty("Delivery")]
    public virtual ICollection<ChangeRequest> ChangeRequests { get; set; } = new List<ChangeRequest>();

    [ForeignKey("CustomerId")]
    [InverseProperty("Deliveries")]
    public virtual Customer? Customer { get; set; }

    [ForeignKey("MerchantId")]
    [InverseProperty("Deliveries")]
    public virtual Merchant? Merchant { get; set; }

    [InverseProperty("Delivery")]
    public virtual ICollection<StatusLog> StatusLogs { get; set; } = new List<StatusLog>();

    [InverseProperty("Delivery")]
    public virtual ICollection<TrackingHistory> TrackingHistories { get; set; } = new List<TrackingHistory>();
}