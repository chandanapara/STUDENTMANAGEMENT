using System;
using System.Collections.Generic;

namespace SMS_MVCNEW.Models;

public partial class Faculty
{
    public int FacultyId { get; set; }

    public string FacultyName { get; set; } = null!;

    public string Department { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Phone { get; set; }
}
