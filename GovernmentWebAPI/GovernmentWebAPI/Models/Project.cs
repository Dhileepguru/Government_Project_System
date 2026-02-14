using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GovernmentWebAPI.Models;

[Table("Project")]
public partial class Project
{
    [Key]
    [Column("ProjectID")]
    [StringLength(20)]
    [Unicode(false)]
    public string ProjectId { get; set; } = null!;

    [StringLength(200)]
    [Unicode(false)]
    public string ProjectName { get; set; } = null!;

    [StringLength(200)]
    [Unicode(false)]
    public string? Location { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? TotalAllocatedFund { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? FundSpent { get; set; }

    public int? ProgressPercentage { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ProjectStatus { get; set; }

    public DateOnly? StartDate { get; set; }

    public DateOnly? EndDate { get; set; }

    [Column("OfficerID")]
    [StringLength(20)]
    [Unicode(false)]
    public string? OfficerId { get; set; }

    [Column("AdminID")]
    [StringLength(20)]
    [Unicode(false)]
    public string? AdminId { get; set; }

    [ForeignKey("AdminId")]
    [InverseProperty("Projects")]
    public virtual Admin? Admin { get; set; }

    [InverseProperty("Project")]
    public virtual ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();

    [InverseProperty("Project")]
    public virtual ICollection<FundTransaction> FundTransactions { get; set; } = new List<FundTransaction>();

    [ForeignKey("OfficerId")]
    [InverseProperty("Projects")]
    public virtual Officer? Officer { get; set; }
}
