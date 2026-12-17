using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WinFormsApp1.Entities;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace WinFormsApp1.Repositories.Implementations;

internal class DisciplineRepository : IDisciplineRepository
{
    private readonly DataContext _context;
    private readonly ILogger<DisciplineRepository> _logger;

    public DisciplineRepository(DataContext context, ILogger<DisciplineRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public void CreateDiscipline(Discipline discipline)
    {
        _logger.LogInformation("Добавление объекта");
        _logger.LogDebug("Объект: {json}", JsonSerializer.Serialize(discipline));
        try
        {
            _context.ChangeTracker.Clear();
            _context.Disciplines.Add(discipline);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при добавлении объекта");
            throw;
        }
    }

    public void UpdateDiscipline(Discipline discipline)
    {
        _logger.LogInformation("Редактирование объекта");
        _logger.LogDebug("Объект: {json}", JsonSerializer.Serialize(discipline));
        try
        {
            _context.ChangeTracker.Clear();
            _context.Disciplines.Update(discipline);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при редактировании объекта");
            throw;
        }
    }

    public void DeleteDiscipline(int id)
    {
        _logger.LogInformation("Удаление объекта");
        _logger.LogDebug("Объект: {id}", id);
        try
        {
            _context.ChangeTracker.Clear();
            var discipline = _context.Disciplines.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception("Объект не найден");
            _context.Disciplines.Remove(discipline);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при удалении объекта");
            throw;
        }
    }

    public Discipline ReadDisciplineById(int id)
    {
        _logger.LogInformation("Получение объекта по идентификатору");
        _logger.LogDebug("Объект: {id}", id);
        try
        {
            var discipline = _context.Disciplines
                .AsNoTracking()
                .FirstOrDefault(x => x.Id == id)
                ?? throw new Exception("Объект не найден");
            _logger.LogDebug("Найденный объект: {json}", JsonSerializer.Serialize(discipline));
            return discipline;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при поиске объекта");
            throw;
        }
    }

    public IEnumerable<Discipline> ReadDisciplines()
    {
        _logger.LogInformation("Получение всех объектов");
        try
        {
            var disciplines = _context.Disciplines
                .AsNoTracking()
                .ToList();
            _logger.LogDebug("Полученные объекты: {json}", JsonSerializer.Serialize(disciplines));
            return disciplines;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при чтении объектов");
            throw;
        }
    }
}