using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GovernmentWebAPI.Models;

[Table("Officer")]
[Index("UserId", Name = "UQ__Officer__1788CCAD03A3A0B2", IsUnique = true)]
public partial class Officer
{
    [Key]
    [Column("OfficerID")]
    [StringLength(20)]
    [Unicode(false)]
    public string OfficerId { get; set; } = null!;

    [Column("UserID")]
    [StringLength(20)]
    [Unicode(false)]
    public string? UserId { get; set; }

    [Column("DepartmentID")]
    [StringLength(20)]
    [Unicode(false)]
    public string? DepartmentId { get; set; }

    [StringLength(15)]
    [Unicode(false)]
    public string? Phone { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? Designation { get; set; }

    [InverseProperty("Officer")]
    public virtual ICollection<Project> Projects { get; set; } = new List<Project>();

    [ForeignKey("UserId")]
    [InverseProperty("Officer")]
    public virtual User? User { get; set; }
}
