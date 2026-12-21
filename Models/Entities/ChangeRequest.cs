using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LastMileTrackingSystem.Models.Entities;

[Table("ChangeRequest")]
[Index("DeliveryId", Name = "IX_ChangeRequest_DeliveryId")]
public partial class ChangeRequest
{
    [Key]
    public int RequestId { get; set; }

    public int? DeliveryId { get; set; }

    [StringLength(500)]
    public string? OldValue { get; set; }

    [StringLength(500)]
    public string? NewValue { get; set; }

    public DateTime? RequestedDate { get; set; }

    [ForeignKey("DeliveryId")]
    [InverseProperty("ChangeRequests")]
    public virtual Delivery? Delivery { get; set; }
}
