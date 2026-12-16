using Application.DTOS.Student;
using Application.Interfaces.Student;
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
        public async Task<ActionResult> GetAllStudentsAsync()
        {
            var result = await _StudentService.GetAllStudentAsync();
            return Ok(result);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult> GetStudentByIdAsync(Guid id)
        {
          var result = await _StudentService.GetStudentByIdAsync(id);
          return Ok(result);
        }
        [HttpPost]
        public async Task<ActionResult> CreateStudentAsync(StudentCreateDTO dto)
        {
           var result = await _StudentService.CreateStudentAsync(dto);
            return Created();
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudentAsync(StudentUpdateDTO dto)
        {
           var result = await _StudentService.UpdateStudentAsync(dto);
           return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudentAsync(Guid id)
        {
           var result = await _StudentService.DeleteStudentAsync(id);
           return Ok(result);
        }
    }
}
