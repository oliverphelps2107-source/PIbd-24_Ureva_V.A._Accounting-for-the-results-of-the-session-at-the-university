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
    public class Exam
    {
        [Key]
        public int Id { get; internal set; }

        [ForeignKey(nameof(Student))]
        public int StudentId { get; internal set; } //ссылка на студента( связь М:М)

        [Required]
        [Column("DisciplineName")]
        public string DisciplineName { get; internal set; } = string.Empty; //ссылка на дисциплину

        [Required]
        [Column("TeacherName")]
        public string TeacherName { get; internal set; } = string.Empty;

        public ExamGrade Grade { get; internal set; }

        public Student? Student { get; internal set; }

        public Exam() { }

        public static Exam CreateOperation(int id, int studentId, string disciplineName, string teacherName, ExamGrade grade)
        {
            return new Exam
            {
                Id = id,
                StudentId = studentId,
                DisciplineName = disciplineName ?? string.Empty,
                TeacherName = teacherName ?? string.Empty,
                Grade = grade
            };
        }
    }
}