using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LastMileTrackingSystem.Models.Entities;

[Table("TrackingHistory")]
[Index("CourierId", "RecordedDate", Name = "IX_TrackingHistory_CourierId_RecordedDate", IsDescending = new[] { false, true })]
[Index("DeliveryId", Name = "IX_TrackingHistory_DeliveryId")]
public partial class TrackingHistory
{
    [Key]
    public int TrackId { get; set; }

    public int? CourierId { get; set; }

    public int? DeliveryId { get; set; }

    [Column(TypeName = "decimal(10, 8)")]
    public decimal? Latitude { get; set; }

    [Column(TypeName = "decimal(11, 8)")]
    public decimal? Longitude { get; set; }

    public DateTime? RecordedDate { get; set; }

    [ForeignKey("CourierId")]
    [InverseProperty("TrackingHistories")]
    public virtual Courier? Courier { get; set; }

    [ForeignKey("DeliveryId")]
    [InverseProperty("TrackingHistories")]
    public virtual Delivery? Delivery { get; set; }
}
