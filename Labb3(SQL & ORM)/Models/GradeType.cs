using System;
using System.Collections.Generic;

namespace Labb3_SQL___ORM_.Models;

public partial class GradeType
{
    public int GradeTypeId { get; set; }

    public string GradeValue { get; set; } = null!;
}
