using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOS.Student
{
    public class StudentDTO
    {
        public string Name { get; set; }
        public DateOnly Dob { get; set; }
        public int TotalPresent { get; set; }
    }
}
