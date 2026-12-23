using System.ComponentModel.DataAnnotations.Schema;

namespace Domain.Entities.Student
{
    public class StudentHobby
    {
        [ForeignKey(nameof(StudentId))]
        public StudentDetail StudentDetail { get; set; }
        public Guid StudentId { get; set;  }
        [ForeignKey(nameof(HobbyId))]
        public Hobby Hobby { get; set; }
        public int HobbyId { get; set; }
    }
}
