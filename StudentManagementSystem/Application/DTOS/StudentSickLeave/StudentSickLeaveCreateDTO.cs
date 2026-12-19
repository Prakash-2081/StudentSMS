using Domain.Entities.Common;

namespace Application.DTOS.StudentSickLeave
{
    public class StudentSickLeaveCreateDTO
    {
        public DateOnly StartDate { get; set; }
        public DateOnly EndDate { get; set; }
        public string Reason { get; set; }
        public ApproveStatus Status { get; set; }
        public Guid StudentId { get; set; }
    }
}
