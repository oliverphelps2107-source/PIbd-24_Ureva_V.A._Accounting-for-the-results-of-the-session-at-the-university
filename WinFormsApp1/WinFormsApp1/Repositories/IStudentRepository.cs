using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Entities;

namespace WinFormsApp1.Repositories
{
    public interface IStudentRepository
    {
        IEnumerable<Student> ReadStudents();
        Student ReadStudentById(int id);
        void CreateStudent(Student student);
    }
}