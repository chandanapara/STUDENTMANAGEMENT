using System;
using System.Collections.Generic;

namespace SMS_MVCNEW.Models;

public partial class Course
{
    public int CourseId { get; set; }

    public string CourseName { get; set; } = null!;

    public string Duration { get; set; } = null!;

    public int Fee { get; set; }
}
