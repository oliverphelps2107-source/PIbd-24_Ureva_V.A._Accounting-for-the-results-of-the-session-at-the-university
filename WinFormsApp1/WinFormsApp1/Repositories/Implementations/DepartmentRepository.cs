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

internal class DepartmentRepository : IDepartmentRepository
{
    private readonly DataContext _context;
    private readonly ILogger<DepartmentRepository> _logger;

    public DepartmentRepository(DataContext context, ILogger<DepartmentRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public void CreateDepartment(Department department)
    {
        _logger.LogInformation("Добавление объекта");
        _logger.LogDebug("Объект: {json}", JsonSerializer.Serialize(department));
        try
        {
            _context.ChangeTracker.Clear();
            _context.Departments.Add(department);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при добавлении объекта");
            throw;
        }
    }

    public void UpdateDepartment(Department department)
    {
        _logger.LogInformation("Редактирование объекта");
        _logger.LogDebug("Объект: {json}", JsonSerializer.Serialize(department));
        try
        {
            _context.ChangeTracker.Clear();
            _context.Departments.Update(department);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при редактировании объекта");
            throw;
        }
    }

    public void DeleteDepartment(int id)
    {
        _logger.LogInformation("Удаление объекта");
        _logger.LogDebug("Объект: {id}", id);
        try
        {
            _context.ChangeTracker.Clear();
            var department = _context.Departments.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception("Объект не найден");
            _context.Departments.Remove(department);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при удалении объекта");
            throw;
        }
    }

    public Department ReadDepartmentById(int id)
    {
        _logger.LogInformation("Получение объекта по идентификатору");
        _logger.LogDebug("Объект: {id}", id);
        try
        {
            var department = _context.Departments
                .Include(d => d.Faculty)
                .AsNoTracking()
                .FirstOrDefault(x => x.Id == id)
                ?? throw new Exception("Объект не найден");
            _logger.LogDebug("Найденный объект: {json}", JsonSerializer.Serialize(department));
            return department;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при поиске объекта");
            throw;
        }
    }

    public IEnumerable<Department> ReadDepartments()
    {
        _logger.LogInformation("Получение всех объектов");
        try
        {
            var departments = _context.Departments
                .Include(d => d.Faculty)
                .AsNoTracking()
                .ToList();
            _logger.LogDebug("Полученные объекты: {json}", JsonSerializer.Serialize(departments));
            return departments;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при чтении объектов");
            throw;
        }
    }
}