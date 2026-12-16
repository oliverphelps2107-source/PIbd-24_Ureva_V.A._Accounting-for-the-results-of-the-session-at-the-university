using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Entities
{
    public class Department
    {
        [Key]
        public int Id { get; internal set; }

        [Required]
        [Column("Name")]
        public string Name { get; internal set; } = string.Empty;

        [ForeignKey(nameof(Faculty))]
        public int FacultyId { get; internal set; }

        public Faculty? Faculty { get; internal set; }

        public Department() { }

        public static Department CreateEntity(int id, string name, int facultyId)
        {
            return new Department
            {
                Id = id,
                Name = name ?? string.Empty,
                FacultyId = facultyId
            };
        }

        public override string ToString() => Name;
    }
}