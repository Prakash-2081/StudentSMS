using Application.IRepositories.Common;
using Domain.Entities.Student;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.IRepositories
{
    public interface IStudentRespository : IRepository<StudentDetails>
    {
    }
}
