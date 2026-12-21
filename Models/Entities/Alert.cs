using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LastMileTrackingSystem.Models.Entities;

[Table("Alert")]
[Index("DeliveryId", Name = "IX_Alert_DeliveryId")]
[Index("Status", Name = "IX_Alert_Status")]
public partial class Alert
{
    [Key]
    public int AlertId { get; set; }

    public int? DeliveryId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? RecipientEmail { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? RecipientPhone { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? AlertType { get; set; }

    [StringLength(500)]
    public string? Message { get; set; }

    public DateTime? SentDate { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Status { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Channel { get; set; }

    [ForeignKey("DeliveryId")]
    [InverseProperty("Alerts")]
    public virtual Delivery? Delivery { get; set; }
}
