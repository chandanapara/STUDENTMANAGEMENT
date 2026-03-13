using System;
using System.Collections.Generic;

namespace SMS_MVCNEW.Models;

public partial class Result
{
    public int ResultId { get; set; }

    public int StudentId { get; set; }

    public string Subject { get; set; } = null!;

    public int Marks { get; set; }

    public string Grade { get; set; } = null!;
}
