using Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Student
{
    public class StudentDetail:BaseEntity
    {
        [Key]
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string StudentCode { get; set; }
        public DateOnly Dob {  get; set; }

        [ForeignKey(nameof(GradeId))]
        public Grade Grade { get; set; }
        public int GradeId { get; set; }
        public bool Gender { get; set; }
        public ICollection<StudentHobby> StudentHobbies { get; set; }
        public ICollection<SickLeave> SickLeaves { get; set; }
    }
}
