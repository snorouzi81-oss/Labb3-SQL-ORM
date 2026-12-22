using System;
using System.Collections.Generic;

namespace Labb3_SQL___ORM_.Models;

public partial class Role
{
    public int RoleId { get; set; }

    public string? Name { get; set; }

    public virtual ICollection<Staff> Staff { get; set; } = new List<Staff>();
}
