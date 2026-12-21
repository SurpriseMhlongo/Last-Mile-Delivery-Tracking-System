using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LastMileTrackingSystem.Models.Entities;

[Table("Merchant")]
public partial class Merchant
{
    [Key]
    public int MerchantId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? BusinessName { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Email { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Phone { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? PasswordHash { get; set; }

    [InverseProperty("Merchant")]
    public virtual ICollection<Courier> Couriers { get; set; } = new List<Courier>();

    [InverseProperty("Merchant")]
    public virtual ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();
}
