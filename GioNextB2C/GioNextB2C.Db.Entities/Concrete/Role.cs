using GioNextB2C.Core.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace GioNextB2C.Db.Entities.Concrete
{
    public class Role : IEntity
    {
        public int RoleId { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public bool IsSystem { get; set; }
        public DateTime CreatedAt { get; set; }

        [NotMapped]
        public List<Permission> Permissions { get; set; }
    }

    public class Permission : IEntity
    {
        public int PermissionId { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public string Category { get; set; }
    }

    public class RolePermission : IEntity
    {
        public int RolePermissionId { get; set; }
        public int RoleId { get; set; }
        public int PermissionId { get; set; }
    }
}
