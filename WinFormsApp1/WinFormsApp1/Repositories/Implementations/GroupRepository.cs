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

internal class GroupRepository : IGroupRepository
{
    private readonly DataContext _context;
    private readonly ILogger<GroupRepository> _logger;

    public GroupRepository(DataContext context, ILogger<GroupRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public void CreateGroup(Group group)
    {
        _logger.LogInformation("Добавление объекта");
        _logger.LogDebug("Объект: {json}", JsonSerializer.Serialize(group));
        try
        {
            _context.ChangeTracker.Clear();
            _context.Groups.Add(group);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при добавлении объекта");
            throw;
        }
    }

    public void UpdateGroup(Group group)
    {
        _logger.LogInformation("Редактирование объекта");
        _logger.LogDebug("Объект: {json}", JsonSerializer.Serialize(group));
        try
        {
            _context.ChangeTracker.Clear();
            _context.Groups.Update(group);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при редактировании объекта");
            throw;
        }
    }

    public void DeleteGroup(int id)
    {
        _logger.LogInformation("Удаление объекта");
        _logger.LogDebug("Объект: {id}", id);
        try
        {
            _context.ChangeTracker.Clear();
            var group = _context.Groups.FirstOrDefault(x => x.Id == id)
                ?? throw new Exception("Объект не найден");
            _context.Groups.Remove(group);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при удалении объекта");
            throw;
        }
    }

    public Group ReadGroupById(int id)
    {
        _logger.LogInformation("Получение объекта по идентификатору");
        _logger.LogDebug("Объект: {id}", id);
        try
        {
            var group = _context.Groups
                .Include(g => g.Department)
                .AsNoTracking()
                .FirstOrDefault(x => x.Id == id)
                ?? throw new Exception("Объект не найден");
            _logger.LogDebug("Найденный объект: {json}", JsonSerializer.Serialize(group));
            return group;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при поиске объекта");
            throw;
        }
    }

    public IEnumerable<Group> ReadGroups()
    {
        _logger.LogInformation("Получение всех объектов");
        try
        {
            var groups = _context.Groups
                .Include(g => g.Department)
                .AsNoTracking()
                .ToList();
            _logger.LogDebug("Полученные объекты: {json}", JsonSerializer.Serialize(groups));
            return groups;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Ошибка при чтении объектов");
            throw;
        }
    }
}