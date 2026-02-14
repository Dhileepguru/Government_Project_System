using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GovernmentWebAPI.Models;

[Table("FundTransaction")]
public partial class FundTransaction
{
    [Key]
    [Column("TransactionID")]
    [StringLength(20)]
    [Unicode(false)]
    public string TransactionId { get; set; } = null!;

    [Column("ProjectID")]
    [StringLength(20)]
    [Unicode(false)]
    public string? ProjectId { get; set; }

    [Column(TypeName = "decimal(18, 2)")]
    public decimal? FundAmount { get; set; }

    [StringLength(200)]
    [Unicode(false)]
    public string? Purpose { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? TransactionDate { get; set; }

    [Column("AdminID")]
    [StringLength(20)]
    [Unicode(false)]
    public string? AdminId { get; set; }

    [ForeignKey("AdminId")]
    [InverseProperty("FundTransactions")]
    public virtual Admin? Admin { get; set; }

    [ForeignKey("ProjectId")]
    [InverseProperty("FundTransactions")]
    public virtual Project? Project { get; set; }
}
