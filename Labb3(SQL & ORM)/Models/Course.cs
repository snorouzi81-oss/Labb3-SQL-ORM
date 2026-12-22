using System;
using System.Collections.Generic;

namespace Labb3_SQL___ORM_.Models;

public partial class Course
{
    public int CourseId { get; set; }

    public string CourseName { get; set; } = null!;
}
