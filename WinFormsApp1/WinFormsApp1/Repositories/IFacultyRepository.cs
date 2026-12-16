using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Entities;

namespace WinFormsApp1.Repositories
{
    public interface IFacultyRepository
    {
        IEnumerable<Faculty> ReadFaculties();
        Faculty ReadFacultyById(int id);
        void CreateFaculty(Faculty faculty);
        void UpdateFaculty(Faculty faculty);
        void DeleteFaculty(int id);
    }
}