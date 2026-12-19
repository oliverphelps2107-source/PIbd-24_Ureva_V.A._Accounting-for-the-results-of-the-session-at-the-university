using Microsoft.Extensions.Logging;
using WinFormsApp1.Reports.Builders;
using WinFormsApp1.Repositories;

namespace WinFormsApp1.Reports;

public class ChartReport
{
    private readonly ISessionResultRepository _sessionResultRepository;
    private readonly ILogger<ChartReport> _logger;

    public ChartReport(ISessionResultRepository sessionResultRepository, ILogger<ChartReport> logger)
    {
        _sessionResultRepository = sessionResultRepository ?? throw new ArgumentNullException(nameof(sessionResultRepository));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public bool CreateChart(string filePath, DateTime dateTime)
    {
        _logger.LogInformation(
            "Формирование PDF-отчета. Файл: {FilePath}, Дата: {Date:dd.MM.yyyy}",
            filePath, dateTime);
        try
        {
            new PdfBuilder(filePath)
                .AddHeader("Распределение стипендий по студентам")
                .AddParagraph($"Дата: {dateTime:dd.MM.yyyy}")
                .AddPieChart("Размер стипендии по студентам", GetData())
                .Build();

            _logger.LogInformation("PDF-отчет успешно сформирован: {FilePath}", filePath);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при формировании PDF-документа");
            return false;
        }
    }

    private List<(string Caption, double Value)> GetData()
    {
        return _sessionResultRepository
            .ReadSessionResults()
            .Where(x => x.Scholarship > 0)//стипендия
            .GroupBy(x => x.StudentId)
            .Select(g => (
                Caption: g.First().Student?.FullName ?? $"Студент #{g.Key}",
                Value: (double)g.Sum(x => x.Scholarship)))
            .ToList();
    }
}