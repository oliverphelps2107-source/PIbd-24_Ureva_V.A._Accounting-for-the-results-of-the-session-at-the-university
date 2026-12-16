using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Entities;

namespace WinFormsApp1.Repositories.Implementations
{
    internal class DepartmentRepository : IDepartmentRepository
    {
        public void CreateDepartment(Department department) { }
        public void DeleteDepartment(int id) { }
        public Department ReadDepartmentById(int id) => Department.CreateEntity(0, string.Empty, 0);
        public IEnumerable<Department> ReadDepartments() => [];
        public void UpdateDepartment(Department department) { }
    }
}