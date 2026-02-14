using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GovernmentWebAPI.Models;

[Table("Admin")]
[Index("UserId", Name = "UQ__Admin__1788CCADDBE305A5", IsUnique = true)]
public partial class Admin
{
    [Key]
    [Column("AdminID")]
    [StringLength(20)]
    [Unicode(false)]
    public string AdminId { get; set; } = null!;

    [Column("UserID")]
    [StringLength(20)]
    [Unicode(false)]
    public string? UserId { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? OfficeLevel { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? Phone { get; set; }

    [InverseProperty("Admin")]
    public virtual ICollection<FundTransaction> FundTransactions { get; set; } = new List<FundTransaction>();

    [InverseProperty("Admin")]
    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();

    [ForeignKey("UserId")]
    [InverseProperty("Admin")]
    public virtual User? User { get; set; }
}
