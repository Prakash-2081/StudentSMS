using Application.DTOS.Student;
using Application.Interfaces.Student;
using Application.Services.Common;
using Application.Services.Utilities;
using Microsoft.AspNetCore.Http.HttpResults;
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
                    //TotalPresent = "20",
                    Dob = "2003-04-16",
                    CreatedDate = DateTimeOffset.Now.ToString(),
                    ModifiedDate = ""
                }
            };
            var responsedata=ApiResponseConverter.SetSuccess(studentData);
            _mockStudentService.Setup(x => x.GetAllStudentAsync()).ReturnsAsync(responsedata);

            //Act
            var result = await _controller.GetAllStudents();

            //Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var returnResult = Assert.IsType<ApiResponse<StudentReadDTO>>(okResult.Value);
            Assert.Single(returnResult.Data);
        }
        [Fact]
        public async Task GetById_ReturnsNotFound_WhenProductDoesNotExist()
        {
            // Arrange
            //var studentData = new StudentReadDTO
            //{
            //    Name = "Suvana Khadka",
            //    TotalPresent = "20",
            //    Dob = "2003-04-16",
            //    CreatedDate = DateTimeOffset.Now.ToString(),
            //    ModifiedDate = ""
            //};
            //var responseData = ApiResponseConverter.SetSuccess(studentData);

            // _mockStudentService
            //    .Setup(x => x.GetStudentByIdAsync(Guid.Parse("7bdcf9e0-7564-4ec1-b66a-17c6a0cb4a24")))
            //    .ReturnsAsync(responseData);

            //Act
            var result = await _controller.GetStudentById(Guid.Parse("7bdcf9e0-7564-4ec1-b66a-17c6a0cb4a24"));

            //Assert
            var notFoundResult=Assert.IsType<NotFoundResult>(result);
            var returnResult = Assert.IsType<ApiResponse<StudentReadDTO>>(notFoundResult);
            Assert.Single(returnResult.Data);
        }
        [Fact]
        public async Task Returns_Created_When_Valid()
        {
            // Arrange
            var studentData = new StudentCreateDTO
            {
                Name = "Prakash Khadka",
                //TotalPresent = 20,
                Dob = DateOnly.Parse("2003-04-16"),
            };
            var responseData = ApiResponseConverter.SetSuccess(studentData);
            _mockStudentService.Setup(x=>x.CreateStudentAsync(studentData)).ReturnsAsync(responseData);

            //Act
            var result = await _controller.CreateStudent(studentData);

            //Assert
            var createdResult = Assert.IsType<Created>(result);
            var returnResult = Assert.IsType<ApiResponse<StudentCreateDTO>>(createdResult);
            Assert.Single(returnResult.Data);
        }
        [Fact]
        public async Task Update_ReturnNoContent_WhenSuccessful()
        {
            //Arrange
            var updateStudent = new StudentUpdateDTO
            {
                Id = Guid.Parse("7bdcf9e0-7564-4ec1-b66a-17c6a0cb4a24"),
                Name = "Prakash Khadka",
                TotalPresent = 20,
                Dob = DateOnly.Parse("2003-04-16"),
            };
            var responseData=ApiResponseConverter.SetSuccess(updateStudent);
            _mockStudentService.Setup(x => x.UpdateStudentAsync(updateStudent)).ReturnsAsync(responseData);

            //Act
            var result = await _controller.UpdateStudent(updateStudent);

            //Assert
            var noContentResult=Assert.IsType<NoContent>(result);
            var returnResult = Assert.IsType<ApiResponse<StudentUpdateDTO>>(noContentResult);
            Assert.Single(returnResult.Data);
        }
        [Fact]
        public async Task Delete_ReturnNoContent_WhenDeleted()
        {
            //Arrange
            Guid deleteId = Guid.Parse("7bdcf9e0-7564-4ec1-b66a-17c6a0cb4a24");
            var responseData = ApiResponseConverter.SetSuccess();
            _mockStudentService.Setup(x => x.DeleteStudentAsync(deleteId)).ReturnsAsync(responseData);

            //Act
            var result=_controller.DeleteStudent(deleteId);

            //Assert
            var noContentResult = Assert.IsType<NoContent>(result);
            var returnResult = Assert.IsType<ApiResponse>(noContentResult);
        }
    }
}
