using System;
using System.Collections.Generic;

namespace SMS_MVCNEW.Models;

public partial class Student
{
    public int StudentId { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Course { get; set; } = null!;

    public string? Phone { get; set; }

    public string? Address { get; set; }
}
