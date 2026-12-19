using Domain.Entities.Common;

namespace Domain.Entities.Student
{
    //one student has many sickleave Student
    //one sickleave has one student SickLeave
    public class SickLeave
    {
        public int Id { get; set; }
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string Reason { get; set; }
        public Status Status { get; set; }

    }
}
