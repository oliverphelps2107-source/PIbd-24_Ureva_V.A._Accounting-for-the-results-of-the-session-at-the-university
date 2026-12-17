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

internal class FacultyRepository : IFacultyRepository
{
    private readonly DataContext _context;
    //использование логгирования
    private readonly ILogger<FacultyRepository> _logger;

    public FacultyRepository(DataContext context, ILogger<FacultyRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public void CreateFaculty(Faculty faculty)
    {
        _logger.LogInformation("Добавление объекта");
        _logger.LogDebug("Объект: {json}", JsonSerializer.Serialize(faculty));
        try
        {
            _context.ChangeTracker.Clear();
            _context.Faculties.Add(faculty);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при добавлении объекта");
            throw;
        }
    }

    public void UpdateFaculty(Faculty faculty)
    {
        _logger.LogInformation("Редактирование объекта");
        _logger.LogDebug("Объект: {json}", JsonSerializer.Serialize(faculty));
        try
        {
            _context.ChangeTracker.Clear();
            _context.Faculties.Update(faculty);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при редактировании объекта");
            throw;
        }
    }

    public void DeleteFaculty(int id)
    {
        _logger.LogInformation("Удаление объекта");
        _logger.LogDebug("Объект: {id}", id);
        try
        {
            _context.ChangeTracker.Clear();
            var faculty = _context.Faculties.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception("Объект не найден");
            _context.Faculties.Remove(faculty);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при удалении объекта");
            throw;
        }
    }

    public Faculty ReadFacultyById(int id)
    {
        _logger.LogInformation("Получение объекта по идентификатору");
        _logger.LogDebug("Объект: {id}", id);
        try
        {
            var faculty = _context.Faculties.AsNoTracking().FirstOrDefault(x => x.Id == id)
                ?? throw new Exception("Объект не найден");
            _logger.LogDebug("Найденный объект: {json}", JsonSerializer.Serialize(faculty));
            return faculty;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при поиске объекта");
            throw;
        }
    }

    public IEnumerable<Faculty> ReadFaculties()
    {
        _logger.LogInformation("Получение всех объектов");
        try
        {
            var faculties = _context.Faculties.AsNoTracking().ToList();
            _logger.LogDebug("Полученные объекты: {json}", JsonSerializer.Serialize(faculties));
            return faculties;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при чтении объектов");
            throw;
        }
    }
}