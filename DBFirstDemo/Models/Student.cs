using System;
using System.Collections.Generic;

namespace DBFirstDemo.Models;

public partial class Student
{
    public int StuId { get; set; }

    public string? StuName { get; set; }

    public string? StuGender { get; set; }

    public DateOnly? StuDob { get; set; }

    public int? CourseId { get; set; }

    
}
