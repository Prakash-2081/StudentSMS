using Domain.Entities.Common;
using System.ComponentModel.DataAnnotations.Schema;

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
        public ApproveStatus Status { get; set; }

        [ForeignKey(nameof(StudentId))]
        public StudentDetail StudentDetail { get; set; }
        public Guid StudentId { get; set; }

    }
}
