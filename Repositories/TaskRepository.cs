using Microsoft.EntityFrameworkCore;
using TaskFlow.Data;
using TaskFlow.Dtos;
using TaskFlow.Interfaces.Repositories;
using TaskFlow.Models;

namespace TaskFlow.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly TaskFlowDbContext _context;
    private readonly ILogger<TaskRepository> _logger;

    public TaskRepository(TaskFlowDbContext context, ILogger<TaskRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<(List<TaskItem> Items, int TotalCount)> GetAllAsync(TaskQueryParameters queryParams)
    {
        var query = _context.Tasks.AsNoTracking().AsQueryable();
        if (queryParams.Status.HasValue)
        {
            query = query.Where(t => t.Status == queryParams.Status.Value);
        }

        if (!string.IsNullOrWhiteSpace(queryParams.Search))
        {
            var search = queryParams.Search.Trim();
            query = query.Where(t => EF.Functions.ILike(t.Title, $"%{search}%"));
        }

        if (queryParams.ProjectId.HasValue)
        {
            query = query.Where(t => t.ProjectId == queryParams.ProjectId.Value);
        }

        var totalCount = await query.CountAsync();

        query = (queryParams.SortBy?.Trim().ToLowerInvariant(), queryParams.SortDescending) switch
        {
            ("title", false) => query.OrderBy(t => t.Title).ThenBy(t => t.Id),
            ("title", true) => query.OrderByDescending(t => t.Title).ThenByDescending(t => t.Id),
            ("deadline", false) => query.OrderBy(t => t.Deadline).ThenBy(t => t.Id),
            ("deadline", true) => query.OrderByDescending(t => t.Deadline).ThenByDescending(t => t.Id),
            ("status", false) => query.OrderBy(t => t.Status).ThenBy(t => t.Id),
            ("status", true) => query.OrderByDescending(t => t.Status).ThenByDescending(t => t.Id),
            (_, true) => query.OrderByDescending(t => t.Id),
            _ => query.OrderBy(t => t.Id),
        };

        query = query
            .Skip((queryParams.Page - 1) * queryParams.PageSize)
            .Take(queryParams.PageSize);

        var items = await query.ToListAsync();
        return (items, totalCount);
    }

    public async Task<TaskItem?> GetByIdAsync(int id)
    {
        return await _context.Tasks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<TaskItem> CreateAsync(TaskItem taskItem)
    {
        _context.Tasks.Add(taskItem);
        await _context.SaveChangesAsync();
        return taskItem;
    }

    public async Task UpdateAsync(TaskItem taskItem)
    {
        _context.Tasks.Update(taskItem);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var taskItem = await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);
        if (taskItem is null)
        {
            _logger.LogWarning("Task with Id: {id} was not found.", id);
            return false;
        }

        _context.Tasks.Remove(taskItem);
        await _context.SaveChangesAsync();

        return true;
    }
}
