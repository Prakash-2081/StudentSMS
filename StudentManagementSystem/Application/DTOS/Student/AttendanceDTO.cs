using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOS.Student
{
    public class AttendanceDTO
    {
        public string Year { get; set; }
        public string Month { get; set; }
        public int SchoolOpenDaysMonthly { get; set; }
    }
}
