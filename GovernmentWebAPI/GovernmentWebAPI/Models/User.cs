using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace GovernmentWebAPI.Models;

[Index("Email", Name = "UQ__Users__A9D10534F4235803", IsUnique = true)]
[Index("UserName", Name = "UQ__Users__C9F2845651EF1778", IsUnique = true)]
public partial class User
{
    [Key]
    [Column("UserID")]
    [StringLength(20)]
    [Unicode(false)]
    public string UserId { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string UserName { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string PasswordHash { get; set; } = null!;

    [StringLength(20)]
    [Unicode(false)]
    public string UserRole { get; set; } = null!;

    [StringLength(100)]
    [Unicode(false)]
    public string Email { get; set; } = null!;

    [Column(TypeName = "datetime")]
    public DateTime? CreatedDate { get; set; }

    [InverseProperty("User")]
    public virtual Admin? Admin { get; set; }

    [InverseProperty("User")]
    public virtual Officer? Officer { get; set; }

    [InverseProperty("User")]
    public virtual Public? Public { get; set; }
}
