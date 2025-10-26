using System.Collections.Generic;
using System.Linq;
using StudentManagement.Models;

namespace StudentManagement.Services
{
    public class InMemoryStudentService : IStudentService
    {
        private readonly List<Student> _students = new();
        private int _nextId = 1;

        public InMemoryStudentService()
        {
            // seed with sample data
            Create(new Student { Name = "Asha Sharma", Email = "asha@example.com", Age = 20 });
            Create(new Student { Name = "Rohit Kumar", Email = "rohit@example.com", Age = 22 });
        }

        public Student Create(Student student)
        {
            student.Id = _nextId++;
            _students.Add(student);
            return student;
        }

        public bool Delete(int id)
        {
            var s = _students.FirstOrDefault(x => x.Id == id);
            if (s == null) return false;
            _students.Remove(s);
            return true;
        }

        public IEnumerable<Student> GetAll() => _students;

        public Student? GetById(int id) => _students.FirstOrDefault(x => x.Id == id);

        public bool Update(Student student)
        {
            var existing = _students.FirstOrDefault(x => x.Id == student.Id);
            if (existing == null) return false;
            existing.Name = student.Name;
            existing.Email = student.Email;
            existing.Age = student.Age;
            return true;
        }
    }
}
