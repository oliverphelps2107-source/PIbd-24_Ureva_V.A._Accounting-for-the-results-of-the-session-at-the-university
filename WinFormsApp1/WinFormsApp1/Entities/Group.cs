using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Entities
{
    public class Group
    {
        [Key]
        public int Id { get; internal set; }

        [Required]
        [Column("Number")]
        public string Number { get; internal set; } = string.Empty;

        [ForeignKey(nameof(Department))]
        public int DepartmentId { get; internal set; }

        public Department? Department { get; internal set; }

        public Group() { }

        public static Group CreateEntity(int id, string number, int departmentId)
        {
            return new Group
            {
                Id = id,
                Number = number ?? string.Empty,
                DepartmentId = departmentId
            };
        }

        public override string ToString() => Number;
    }
}