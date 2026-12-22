using System;
using System.Collections.Generic;

namespace Labb3_SQL___ORM_.Models;

public partial class Grade
{
    public int GradeId { get; set; }

    public int Value { get; set; }

    public DateOnly GradeDate { get; set; }

    public int StudentId { get; set; }

    public int CourseId { get; set; }
}
