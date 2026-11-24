using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.Student
{
    public class Attendance
    {
        public int Id { get; set; }
        public string Year{ get; set; }
        public string Month { get; set; }
        public int SchoolOpenDaysMonthly { get; set; }
    }
}
