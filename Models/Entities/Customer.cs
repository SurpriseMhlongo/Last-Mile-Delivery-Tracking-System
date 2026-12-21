using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace LastMileTrackingSystem.Models.Entities;

[Table("Customer")]
public partial class Customer
{
    [Key]
    public int CustomerId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? FirstName { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? LastName { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? Phone { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? Email { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? PasswordHash { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? DeliveryStreet { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DeliverySurburb { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? DeliveryCity { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? DeliveryPostalCode { get; set; }

    [InverseProperty("Customer")]
    public virtual ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();
}
