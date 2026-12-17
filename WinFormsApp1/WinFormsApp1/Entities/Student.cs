using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Entities.Enums;

namespace WinFormsApp1.Entities
{
    public class Student
    {
        [Key]
        public int Id { get; internal set; }

        [Required]
        [Column("FullName")]
        public string FullName { get; internal set; } = string.Empty;

        public StudentStatus Status { get; internal set; }

        [ForeignKey(nameof(Group))]
        public int GroupId { get; internal set; }

        public Group? Group { get; internal set; }

        public Student() { }

        //статич.метод для создания обьекта
        public static Student CreateEntity(int id, string fullName, StudentStatus status, int groupId)
        {
            return new Student
            {
                Id = id,
                FullName = fullName ?? string.Empty, //защита от нул
                Status = status,
                GroupId = groupId
            };
        }

        public override string ToString() => FullName;
    }
}