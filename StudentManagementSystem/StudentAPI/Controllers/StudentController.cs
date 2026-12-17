using Application.DTOS.Student;
using Application.Interfaces.Student;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace StudentAPI.Controllers
{
    [Route("api/Student")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _StudentService;
        public StudentController(IStudentService StudentService)
        {
            _StudentService = StudentService;
        }
        [HttpGet]
        public async Task<ActionResult> GetAllStudents()
        {
            var result = await _StudentService.GetAllStudentAsync();
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult> GetStudentById(Guid id)
        {
          var result = await _StudentService.GetStudentByIdAsync(id);
            if(result == null)
            {
                return NotFound();
            }
          return Ok(result);
        }
        [HttpPost]
        public async Task<ActionResult> CreateStudent(StudentCreateDTO dto)
        {
           var result = await _StudentService.CreateStudentAsync(dto);
            return Created();
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(StudentUpdateDTO dto)
        {
           var result = await _StudentService.UpdateStudentAsync(dto);
           return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(Guid id)
        {
           var result = await _StudentService.DeleteStudentAsync(id);
           return NoContent();
        }
    }
}
