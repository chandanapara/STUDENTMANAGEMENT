using System;

namespace SMS_MVCNEW.Models
{
    public partial class Attendance
    {
        public int AttendanceId { get; set; }

        public int StudentId { get; set; }

        public DateTime Date { get; set; }

        public string Status { get; set; } = null!;
    }
}