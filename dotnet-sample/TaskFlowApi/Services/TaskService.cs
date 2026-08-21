using TaskFlowApi.Models;
using TaskFlowApi.Repo;

namespace TaskFlowApi.Services;

// Thin service layer over TaskRepo. Mirrors src/services/taskService.ts.
public class TaskService
{
    private readonly TaskRepo _repo;

    public TaskService(TaskRepo repo)
    {
        _repo = repo;
    }

    public Page<TaskItem> List(int page, int size, string? userId, string? status)
    {
        IEnumerable<TaskItem> items = _repo.ListTasks();
        if (!string.IsNullOrEmpty(userId))
        {
            items = items.Where(t => t.UserId == userId);
        }
        if (!string.IsNullOrEmpty(status))
        {
            items = items.Where(t => t.Status == status);
        }

        var all = items.ToList();
        var pageItems = all.Skip(page * size).Take(size).ToList();
        return new Page<TaskItem>(pageItems, page, size, all.Count);
    }

    public TaskItem? GetById(string id) => _repo.FindTaskById(id);

    public TaskItem Create(string userId, string title, string description, string dueDate, double cost)
    {
        var task = new TaskItem
        {
            Id = Guid.NewGuid().ToString("N"),
            UserId = userId,
            Title = title,
            Description = description,
            Status = "open",
            DueDate = dueDate,
            Cost = cost,
            CreatedAt = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ"),
        };
        _repo.InsertTask(task);
        return task;
    }

    public TaskItem? Update(string id, string? title, string? description, string? dueDate, double? cost, string? status)
    {
        return _repo.UpdateTask(id, task =>
        {
            if (title is not null) task.Title = title;
            if (description is not null) task.Description = description;
            if (dueDate is not null) task.DueDate = dueDate;
            if (cost is not null) task.Cost = cost.Value;
            if (status is not null) task.Status = status;
        });
    }

    public TaskItem? Complete(string id) => _repo.UpdateTask(id, task => task.Status = "done");

    public bool Remove(string id) => _repo.DeleteTask(id);
}
