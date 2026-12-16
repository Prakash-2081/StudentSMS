using Application.DTOS.Student;
using Application.Interfaces.Student;
using Application.Services.Common;
using Application.Services.Utilities;
using Microsoft.AspNetCore.Mvc;
using Moq;
using StudentAPI.Controllers;

namespace StudentAPI.Testing
{
    public class StudentControllerTest
    {
        private readonly Mock<IStudentService> _mockStudentService;
        private readonly StudentController _controller;

        public StudentControllerTest()
        {
            _mockStudentService = new Mock<IStudentService>();
            _controller = new StudentController(_mockStudentService.Object);
        }
        [Fact]
        public async Task ReturnOkWithListOfStudent()
        {
            //Arrange
            var studentData = new List<StudentReadDTO>
            {
                new StudentReadDTO
                {
                    Name = "Suvana Khadka",
                    TotalPresent = "20",
                    Dob = "2003-04-16",
                    CreatedDate = DateTimeOffset.Now.ToString(),
                    ModifiedDate = ""
                }
            };
            var responsedata=ApiResponseConverter.SetSuccess(studentData);
            _mockStudentService.Setup(x => x.GetAllStudentAsync()).ReturnsAsync(responsedata);

            //Act
            var result = await _controller.GetAllStudentsAsync();

            //Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnResult = Assert.IsType<ApiResponse<StudentReadDTO>>(okResult.Value);
            Assert.Single(returnResult.Data);
        }
    }
}
