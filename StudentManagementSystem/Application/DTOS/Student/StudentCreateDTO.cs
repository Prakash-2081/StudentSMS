namespace Application.DTOS.Student
{
    public class StudentCreateDTO
    {
        public string Name { get; set; }
        public DateOnly Dob { get; set; }
        public int TotalPresent { get; set; }
    }
}
