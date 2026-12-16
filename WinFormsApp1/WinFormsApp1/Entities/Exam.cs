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
        public int StudentId { get; internal set; }

        [ForeignKey(nameof(Discipline))]
        public int DisciplineId { get; internal set; }

        public ExamGrade Grade { get; internal set; }

        public Student? Student { get; internal set; }
        public Discipline? Discipline { get; internal set; }

        public Exam() { }

        public static Exam CreateOperation(int id, int studentId, int disciplineId, ExamGrade grade)
        {
            return new Exam
            {
                Id = id,
                StudentId = studentId,
                DisciplineId = disciplineId,
                Grade = grade
            };
        }
    }
}