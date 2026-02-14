using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GovernmentWebAPI.Models;

[Table("Complaint")]
public partial class Complaint
{
    [Key]
    [Column("ComplaintID")]
    [StringLength(20)]
    [Unicode(false)]
    public string ComplaintId { get; set; } = null!;

    [Column("ProjectID")]
    [StringLength(20)]
    [Unicode(false)]
    public string? ProjectId { get; set; }

    [Column("PublicID")]
    [StringLength(20)]
    [Unicode(false)]
    public string? PublicId { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? IssueType { get; set; }

    [Column(TypeName = "text")]
    public string? Description { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? ComplaintImage { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? RaisedDate { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? ComplaintStatus { get; set; }

    [ForeignKey("ProjectId")]
    [InverseProperty("Complaints")]
    public virtual Project? Project { get; set; }

    [ForeignKey("PublicId")]
    [InverseProperty("Complaints")]
    public virtual Public? Public { get; set; }
}
