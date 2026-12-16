using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Entities;

namespace WinFormsApp1.Repositories.Implementations
{
    internal class ExamRepository : IExamRepository
    {
        public void CreateExam(Exam exam) { }
        public IEnumerable<Exam> ReadExams() => [];
    }
}