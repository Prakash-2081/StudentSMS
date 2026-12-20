using Domain.Entities.Common;

namespace Domain.Entities.Student
{
    public class Grade:BaseEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<StudentDetail> StudentDetails { get; set; }
    }
}
