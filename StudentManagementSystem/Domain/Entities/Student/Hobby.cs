namespace Domain.Entities.Student
{
    //one hobby many student  Hobby
    //one student many hobbies  Student

    //one student has one grade  Student
    //one grade has many student  Grade
    public class Hobby
    {
        public int Id { get; set; }
        public string Name { get; set; }    
        public ICollection<StudentDetail> StudentDetails { get; set; }
    }
}
