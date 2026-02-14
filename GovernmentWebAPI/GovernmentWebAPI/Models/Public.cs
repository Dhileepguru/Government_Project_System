using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GovernmentWebAPI.Models;

[Table("Public")]
[Index("UserId", Name = "UQ__Public__1788CCADD319C806", IsUnique = true)]
[Index("AadharNo", Name = "UQ__Public__40DC83D170F80503", IsUnique = true)]
public partial class Public
{
    [Key]
    [Column("PublicID")]
    [StringLength(20)]
    [Unicode(false)]
    public string PublicId { get; set; } = null!;

    [Column("UserID")]
    [StringLength(20)]
    [Unicode(false)]
    public string? UserId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? FullName { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string AadharNo { get; set; } = null!;

    [InverseProperty("Public")]
    public virtual ICollection<Complaint> Complaints { get; set; } = new List<Complaint>();

    [ForeignKey("UserId")]
    [InverseProperty("Public")]
    public virtual User? User { get; set; }
}
