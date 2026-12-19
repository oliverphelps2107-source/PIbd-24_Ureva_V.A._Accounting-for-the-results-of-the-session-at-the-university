using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using WinFormsApp1.Entities;

namespace WinFormsApp1.Repositories.Implementations;

internal class ExamRepository : IExamRepository
{
    private readonly DataContext _context;
    private readonly ILogger<ExamRepository> _logger;
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        ReferenceHandler = ReferenceHandler.IgnoreCycles
    };

    public ExamRepository(DataContext context, ILogger<ExamRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public void CreateExam(Exam exam)
    {
        _logger.LogInformation("Добавление объекта (транзакция)");
        _logger.LogDebug("Объект: {json}", JsonSerializer.Serialize(exam, _jsonOptions));
        //транзакции
        using var transaction = _context.Database.BeginTransaction();
        try
        {
            _context.ChangeTracker.Clear();
            _context.Exams.Add(exam);
            _context.SaveChanges();

            transaction.Commit();
            _logger.LogInformation("Транзакция завершена успешно");
        }
        catch (Exception ex)
        {
            transaction.Rollback();
            _logger.LogError(ex, "Ошибка при добавлении объекта");
            throw;
        }
    }

    public IEnumerable<Exam> ReadExams()
    {
        _logger.LogInformation("Получение всех объектов");
        try
        {
            var exams = _context.Exams
                .Include(e => e.Student)
                 .ThenInclude(s => s.Group)
                .Include(e => e.Discipline)
                .AsNoTracking()
                .ToList();
            _logger.LogDebug("Полученные объекты: {json}", JsonSerializer.Serialize(exams, _jsonOptions));
            return exams;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при чтении объектов");
            throw;
        }
    }
}