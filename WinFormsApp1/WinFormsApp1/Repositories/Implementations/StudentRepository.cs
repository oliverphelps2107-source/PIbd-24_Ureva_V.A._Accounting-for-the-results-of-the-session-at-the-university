using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Entities;
using WinFormsApp1.Entities.Enums;

namespace WinFormsApp1.Repositories.Implementations
{
    internal class StudentRepository : IStudentRepository
    {
        public void CreateStudent(Student student) { }
        public Student ReadStudentById(int id) => Student.CreateEntity(0, string.Empty, StudentStatus.None, 0);
        public IEnumerable<Student> ReadStudents() => [];
    }
}