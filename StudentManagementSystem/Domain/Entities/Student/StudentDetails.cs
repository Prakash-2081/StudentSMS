using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities.Student
{
    public class StudentDetails
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public DateOnly Dob {  get; set; }
        public int TotalPresent { get; set; }
        public DateTimeOffset CreatedDate { get; set; }
        public DateTimeOffset? ModifiedDate { get; set; }
    }
}
