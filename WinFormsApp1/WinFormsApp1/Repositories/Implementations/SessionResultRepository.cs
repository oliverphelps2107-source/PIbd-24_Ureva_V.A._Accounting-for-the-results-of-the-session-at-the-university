using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Entities;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace WinFormsApp1.Repositories.Implementations;

internal class SessionResultRepository : ISessionResultRepository
{
    private readonly DataContext _context;
    private readonly ILogger<SessionResultRepository> _logger;
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        ReferenceHandler = ReferenceHandler.IgnoreCycles
    };

    public SessionResultRepository(DataContext context, ILogger<SessionResultRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public void CreateSessionResult(SessionResult result)
    {
        _logger.LogInformation("Добавление объекта");
        _logger.LogDebug("Объект: {json}", JsonSerializer.Serialize(result, _jsonOptions));
        try
        {
            _context.ChangeTracker.Clear();
            _context.SessionResults.Add(result);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при добавлении объекта");
            throw;
        }
    }

    public IEnumerable<SessionResult> ReadSessionResults()
    {
        _logger.LogInformation("Получение всех объектов");
        try
        {
            var results = _context.SessionResults
                .Include(r => r.Student)
                .AsNoTracking()
                .ToList();
            _logger.LogDebug("Полученные объекты: {json}", JsonSerializer.Serialize(results, _jsonOptions));
            return results;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при чтении объектов");
            throw;
        }
    }
}