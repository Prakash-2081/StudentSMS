using Application.DTOS.Student;
using Application.Interfaces.Student;
using Microsoft.AspNetCore.Http;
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
            try
            {
                var result = await _StudentService.GetAllStudentAsync();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpPost]
        public async Task<ActionResult> CreateStudents(StudentCreateDTO dto)
        {
            try
            {
                var result = await _StudentService.CreateStudentAsync(dto);
                return Created();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
