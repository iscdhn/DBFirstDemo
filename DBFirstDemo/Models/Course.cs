using System;
using System.Collections.Generic;

namespace DBFirstDemo.Models;

public partial class Course
{
    public int CourseId { get; set; }

    public string? CourseName { get; set; }

    public string? CourseDuration { get; set; }

    public double? CourseFee { get; set; }

    public virtual ICollection<Student> Students { get; set; } = new List<Student>();
}
