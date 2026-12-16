using Microsoft.Extensions.Logging;
using WinFormsApp1.Entities.Enums;
using WinFormsApp1.Reports.Builders;
using WinFormsApp1.Repositories;

namespace WinFormsApp1.Reports;

public class TableReport
{
    private readonly IExamRepository _examRepository;
    private readonly IStudentRepository _studentRepository;
    private readonly ILogger<TableReport> _logger;

    private static readonly string[] HeaderRow = ["Студент", "Группа", "Дисциплина", "Оценка", "Дата"];

    public TableReport(
        IExamRepository examRepository,
        IStudentRepository studentRepository,
        ILogger<TableReport> logger)
    {
        _examRepository = examRepository ?? throw new ArgumentNullException(nameof(examRepository));
        _studentRepository = studentRepository ?? throw new ArgumentNullException(nameof(studentRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public bool CreateTable(string filePath, int groupId, DateTime startDate, DateTime endDate)
    {
        _logger.LogInformation(
            "Формирование Excel-отчета. Файл: {FilePath}, GroupId: {GroupId}, Период: {Start:dd.MM.yyyy} - {End:dd.MM.yyyy}",
            filePath, groupId, startDate, endDate);
        try
        {
            var group = _studentRepository.ReadStudents()
                .FirstOrDefault(s => s.Id == groupId)?.Group?.Number
                ?? $"Группа #{groupId}";

            new ExcelBuilder(filePath)
                .AddHeader("Ведомость по экзаменам", 0, 5)
                .AddParagraph($"Группа: {group}", 0)
                .AddParagraph($"за период с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}", 0)
                .AddTable([24, 14, 24, 10, 14], GetData(groupId, startDate, endDate))
                .Build();

            _logger.LogInformation("Excel-отчет успешно сформирован: {FilePath}", filePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при формировании Excel-документа");
            return false;
        }
    }

    private List<string[]> GetData(int groupId, DateTime startDate, DateTime endDate)
    {
        var students = _studentRepository.ReadStudents()
            .Where(s => s.GroupId == groupId)
            .ToDictionary(s => s.Id, s => s);

        var exams = _examRepository.ReadExams()
            .Where(e => students.ContainsKey(e.StudentId))
            .Select(e => new
            {
                StudentName = e.Student?.FullName ?? e.StudentId.ToString(),
                GroupNumber = e.Student?.Group?.Number ?? string.Empty,
                DisciplineName = e.Discipline?.Name ?? e.DisciplineId.ToString(),
                Grade = (int)e.Grade
            })
            .OrderBy(e => e.StudentName)
            .ThenBy(e => e.DisciplineName)
            .ToList();

        var result = new List<string[]> { HeaderRow };
        result.AddRange(exams.Select(e => new[]
        {
            e.StudentName,
            e.GroupNumber,
            e.DisciplineName,
            e.Grade.ToString(),
            string.Empty
        }));

        result.Add(
        [
            "Итого",
            string.Empty,
            string.Empty,
            exams.Count > 0
                ? exams.Average(e => (double)e.Grade).ToString("F2")
                : "0",
            string.Empty
        ]);

        return result;
    }
}