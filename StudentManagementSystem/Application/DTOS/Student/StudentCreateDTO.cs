namespace Application.DTOS.Student
{
    public class StudentCreateDTO
    {
        public string Name { get; set; }
        public DateOnly Dob { get; set; }
        public int GradeId { get; set; }
        public string StudentCode { get; set; }
        public List<int> HobbyIds { get; set; }
        public bool Gender { get; set; }
    }
}
