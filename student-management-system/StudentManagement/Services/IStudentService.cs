using System.Collections.Generic;
using StudentManagement.Models;

namespace StudentManagement.Services
{
    public interface IStudentService
    {
        IEnumerable<Student> GetAll();
        Student? GetById(int id);
        Student Create(Student student);
        bool Update(Student student);
        bool Delete(int id);
    }
}
