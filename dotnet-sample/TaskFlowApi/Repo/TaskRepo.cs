using TaskFlowApi.Models;

namespace TaskFlowApi.Repo;

// In-memory data store, seeded once at startup. Mirrors src/repo/taskRepo.ts.
// Registered as a singleton so all requests share the same in-process state,
// the same role module-level state plays in the Node version.
public class TaskRepo
{
    private static readonly DateTime FixtureAnchor = new(2026, 6, 15, 12, 0, 0, DateTimeKind.Utc);

    private static string Iso(double daysFromNow) =>
        FixtureAnchor.AddDays(daysFromNow).ToString("yyyy-MM-ddTHH:mm:ss.fffZ");

    private readonly List<User> _users;
    private readonly List<TaskItem> _tasks;

    public TaskRepo()
    {
        _users = new List<User>
        {
            new() { Id = "u1", Name = "Ada Lovelace", Email = "ada@taskflow.dev" },
            new() { Id = "u2", Name = "Grace Hopper", Email = "grace@taskflow.dev" },
            new() { Id = "u3", Name = "Alan Turing", Email = "alan@taskflow.dev" },
        };

        // id, userId, title, description, status, dueDate offset, cost, createdAt offset
        var seed = new (string Id, string UserId, string Title, string Description, string Status, double Due, double Cost, double Created)[]
        {
            ("t1", "u1", "Draft proposal", "Write the initial draft", "open", 0, 0.1, -10),
            ("t2", "u1", "Review budget", "Check Q3 budget", "open", 0, 0.2, -9),
            ("t3", "u1", "Client call", "Sync with client", "in_progress", 2, 15.5, -8),
            ("t4", "u1", "Overdue invoice", "Follow up on late invoice", "open", -5, 250, -20),
            ("t5", "u1", "Archive old docs", "Cleanup shared drive", "done", -30, 0, -40),
            ("t6", "u1", "Far future planning", "Roadmap for next year", "open", 365, 1000, -1),
            ("t7", "u1", "Zero cost favor", "Small favor for teammate", "open", 5, 0, -2),
            ("t8", "u1", "Fractional cost supplies", "Buy office supplies", "open", 3, 0.3, -3),
            ("t9", "u2", "Design review", "Review new mockups", "open", 1, 45, -6),
            ("t10", "u2", "Overdue report", "Send weekly report", "open", -2, 0, -15),
            ("t11", "u2", "Sprint planning", "Plan next sprint", "in_progress", 4, 0, -4),
            ("t12", "u2", "Fix flaky test", "Investigate CI flakiness", "open", 1, 12.75, -1),
            ("t13", "u2", "Onboard new hire", "Prepare onboarding docs", "open", 7, 0.1, -5),
            ("t14", "u2", "Update dependencies", "Bump npm packages", "done", -10, 0, -25),
            ("t15", "u2", "Far future audit", "Annual compliance audit", "open", 300, 500, -2),
            ("t16", "u2", "Today deadline", "Submit expense report", "open", 0, 0.2, -1),
            ("t17", "u3", "Refactor auth module", "Clean up auth code", "in_progress", 6, 0, -7),
            ("t18", "u3", "Overdue security patch", "Apply CVE patch", "open", -1, 0, -3),
            ("t19", "u3", "Write unit tests", "Increase coverage", "open", 3, 0, -2),
            ("t20", "u3", "Team offsite", "Plan team offsite", "open", 45, 3000, -10),
            ("t21", "u3", "Fractional supplies 2", "Buy stationery", "open", 2, 0.1, -1),
            ("t22", "u3", "Far future migration", "Plan DB migration", "open", 180, 800, -5),
            ("t23", "u3", "Today code freeze", "Prep release", "open", 0, 0, -1),
            ("t24", "u3", "Zero cost review", "Peer code review", "done", -3, 0, -6),
            ("t25", "u3", "Overdue renewal", "Renew domain", "open", -15, 20, -30),
        };

        _tasks = seed.Select(s => new TaskItem
        {
            Id = s.Id,
            UserId = s.UserId,
            Title = s.Title,
            Description = s.Description,
            Status = s.Status,
            DueDate = Iso(s.Due),
            Cost = s.Cost,
            CreatedAt = Iso(s.Created),
        }).ToList();
    }

    // --- users ---
    public IReadOnlyList<User> ListUsers() => _users;

    public User? FindUserById(string id) => _users.FirstOrDefault(u => u.Id == id);

    public User InsertUser(User user)
    {
        _users.Add(user);
        return user;
    }

    public User? UpdateUser(string id, Action<User> patch)
    {
        var user = FindUserById(id);
        if (user is null) return null;
        patch(user);
        return user;
    }

    public bool DeleteUser(string id)
    {
        var user = FindUserById(id);
        if (user is null) return false;
        _users.Remove(user);
        return true;
    }

    // --- tasks ---
    public IReadOnlyList<TaskItem> ListTasks() => _tasks;

    public TaskItem? FindTaskById(string id) => _tasks.FirstOrDefault(t => t.Id == id);

    public TaskItem InsertTask(TaskItem task)
    {
        _tasks.Add(task);
        return task;
    }

    public TaskItem? UpdateTask(string id, Action<TaskItem> patch)
    {
        var task = FindTaskById(id);
        if (task is null) return null;
        patch(task);
        return task;
    }

    public bool DeleteTask(string id)
    {
        var task = FindTaskById(id);
        if (task is null) return false;
        _tasks.Remove(task);
        return true;
    }
}
