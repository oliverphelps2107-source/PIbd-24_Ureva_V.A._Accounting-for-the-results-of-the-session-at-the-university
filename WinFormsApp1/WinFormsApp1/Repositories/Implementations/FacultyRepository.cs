using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Entities;

namespace WinFormsApp1.Repositories.Implementations
{
    internal class FacultyRepository : IFacultyRepository
    {
        public void CreateFaculty(Faculty faculty) { }
        public void DeleteFaculty(int id) { }
        public Faculty ReadFacultyById(int id) => Faculty.CreateEntity(0, string.Empty);
        public IEnumerable<Faculty> ReadFaculties() => [];
        public void UpdateFaculty(Faculty faculty) { }
    }
}