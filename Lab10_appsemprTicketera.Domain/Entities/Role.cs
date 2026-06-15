using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Lab10appsempr.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Lab10appsempr.Domain.Entities;

[Table("roles")]
[Index("RoleName", Name = "roles_role_name_key", IsUnique = true)]
public partial class Role
{
    [Key]
    [Column("role_id")]
    public Guid RoleId { get; set; }

    [Column("role_name")]
    [StringLength(50)]
    public string RoleName { get; set; } = null!;

    [InverseProperty("Role")]
    public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
}
