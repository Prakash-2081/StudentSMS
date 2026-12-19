using Application.DTOS.StudentSickLeave;
using Application.Interfaces.Student;
using Application.Services.Common;
using Microsoft.AspNetCore.Mvc;

namespace StudentAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SickLeaveController : ControllerBase
    {
        private readonly ISickLeaveService _sickLeaveService;

        public SickLeaveController(ISickLeaveService sickLeaveService)
        {
            _sickLeaveService = sickLeaveService;
        }

        [HttpPost]
        public async Task<ActionResult> CreateSickLeave(StudentSickLeaveCreateDTO dto)
        {
            var result=await _sickLeaveService.CreateSickLeaveAsync(dto);
            if (result.Status == Status.Failed)
            {
                return BadRequest(result.Message);
            }
            return Created();
        }
    }
}
