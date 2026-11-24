using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOS.Student
{
    public class StudentReadDTO
    {
        public string Name { get; set; }
        public string Dob { get; set; }
        public string TotalPresent { get; set; }
        public string CreatedDate { get; set; }
        public string ModifiedDate { get; set; }
    }
}
