using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LastMileTrackingSystem.Models.Entities;

[Table("StatusLog")]
[Index("DeliveryId", Name = "IX_StatusLog_DeliveryId")]
public partial class StatusLog
{
    [Key]
    public int LogId { get; set; }

    public int? DeliveryId { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? PreviousStatus { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? NewStatus { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ChangedBy { get; set; }

    public DateTime? ChangedDate { get; set; }

    [ForeignKey("DeliveryId")]
    [InverseProperty("StatusLogs")]
    public virtual Delivery? Delivery { get; set; }
}
