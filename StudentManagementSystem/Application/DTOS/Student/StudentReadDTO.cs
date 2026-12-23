namespace Application.DTOS.Student
{
    public class StudentReadDTO
    {
        public string Name { get; set; }
        public string Grade { get; set; }
        public string StudentCode { get; set; }
        public string CreatedDate { get; set; }
        public string ModifiedDate { get; set; }
        public string Gender { get; set; }
        public string IsActive { get; set; }
        public StudentReadDTORemainDetails StudentReadDTORemainDetails { get; set; }
    }
    public class StudentReadDTORemainDetails
    {   
        public string Dob { get; set; }
        public List<string> HobbyIds { get; set; }
    }
}
