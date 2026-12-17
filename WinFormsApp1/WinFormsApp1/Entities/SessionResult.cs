using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1.Entities
{
    public class SessionResult
    {
        [Key]
        public int Id { get; internal set; }

        [ForeignKey(nameof(Student))]
        public int StudentId { get; internal set; }

        public double AverageGrade { get; internal set; }
        public decimal Scholarship { get; internal set; }

        public Student? Student { get; internal set; }

        public SessionResult() { }

        public static SessionResult CreateOperation(int id, int studentId, double averageGrade, decimal scholarship)
        {
            return new SessionResult
            {
                Id = id,
                StudentId = studentId,
                AverageGrade = averageGrade,
                Scholarship = scholarship
            };
        }
    }
}