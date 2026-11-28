using System.Text.Json;

const string FileName = "tasks.json";

if (args.Length == 0)
{
    ShowHelp();
    return;
}

List<TaskItem> tasks = LoadTasks();
string command = args[0].ToLowerInvariant();

try
{
    switch (command)
    {
        case "add":
            if (args.Length < 2 || string.IsNullOrWhiteSpace(args[1]))
            {
                Console.WriteLine("Usage: task-cli add \"description\"");
                return;
            }
            AddTask(tasks, args[1]);
            break;

        case "update":
            if (args.Length < 3 || !int.TryParse(args[1], out int updateId) || string.IsNullOrWhiteSpace(args[2]))
            {
                Console.WriteLine("Usage: task-cli update <id> \"new description\"");
                return;
            }
            UpdateTask(tasks, updateId, args[2]);
            break;

        case "delete":
            if (args.Length < 2 || !int.TryParse(args[1], out int deleteId))
            {
                Console.WriteLine("Usage: task-cli delete <id>");
                return;
            }
            DeleteTask(tasks, deleteId);
            break;

        case "mark-in-progress":
            if (args.Length < 2 || !int.TryParse(args[1], out int progressId))
            {
                Console.WriteLine("Usage: task-cli mark-in-progress <id>");
                return;
            }
            ChangeStatus(tasks, progressId, "in-progress");
            break;

        case "mark-done":
            if (args.Length < 2 || !int.TryParse(args[1], out int doneId))
            {
                Console.WriteLine("Usage: task-cli mark-done <id>");
                return;
            }
            ChangeStatus(tasks, doneId, "done");
            break;

        case "list":
            string? filter = args.Length >= 2 ? args[1].ToLowerInvariant() : null;
            ListTasks(tasks, filter);
            break;

        default:
            Console.WriteLine($"Unknown command: '{args[0]}'");
            ShowHelp();
            break;
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Unexpected error: {ex.Message}");
}

static List<TaskItem> LoadTasks()
{
    if (!File.Exists(FileName))
    {
        var emptyList = new List<TaskItem>();
        SaveTasks(emptyList);
        return emptyList;
    }

    string json = File.ReadAllText(FileName);
    if (string.IsNullOrWhiteSpace(json))
    {
        return new List<TaskItem>();
    }

    return JsonSerializer.Deserialize<List<TaskItem>>(json) ?? new List<TaskItem>();
}

static void SaveTasks(List<TaskItem> tasks)
{
    var options = new JsonSerializerOptions { WriteIndented = true };
    string json = JsonSerializer.Serialize(tasks, options);
    File.WriteAllText(FileName, json);
}

static void AddTask(List<TaskItem> tasks, string description)
{
    int nextId = tasks.Count == 0 ? 1 : tasks.Max(t => t.Id) + 1;
    string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

    var task = new TaskItem
    {
        Id = nextId,
        Description = description,
        Status = "todo",
        CreatedAt = now,
        UpdatedAt = now
    };

    tasks.Add(task);
    SaveTasks(tasks);
    Console.WriteLine($"Task added successfully (ID: {task.Id})");
}

static void UpdateTask(List<TaskItem> tasks, int id, string newDescription)
{
    TaskItem? task = tasks.FirstOrDefault(t => t.Id == id);
    if (task is null)
    {
        Console.WriteLine($"Task with ID {id} not found.");
        return;
    }

    task.Description = newDescription;
    task.UpdatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
    SaveTasks(tasks);
    Console.WriteLine($"Task updated successfully (ID: {task.Id})");
}

static void DeleteTask(List<TaskItem> tasks, int id)
{
    TaskItem? task = tasks.FirstOrDefault(t => t.Id == id);
    if (task is null)
    {
        Console.WriteLine($"Task with ID {id} not found.");
        return;
    }

    tasks.Remove(task);
    SaveTasks(tasks);
    Console.WriteLine($"Task deleted successfully (ID: {id})");
}

static void ChangeStatus(List<TaskItem> tasks, int id, string status)
{
    TaskItem? task = tasks.FirstOrDefault(t => t.Id == id);
    if (task is null)
    {
        Console.WriteLine($"Task with ID {id} not found.");
        return;
    }

    task.Status = status;
    task.UpdatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
    SaveTasks(tasks);
    Console.WriteLine($"Task marked as {status} (ID: {task.Id})");
}

static void ListTasks(List<TaskItem> tasks, string? filter)
{
    IEnumerable<TaskItem> filtered = tasks;

    if (!string.IsNullOrWhiteSpace(filter))
    {
        if (filter == "not-done")
        {
            filtered = tasks.Where(t => t.Status != "done");
        }
        else if (filter is "todo" or "in-progress" or "done")
        {
            filtered = tasks.Where(t => t.Status == filter);
        }
        else
        {
            Console.WriteLine($"Invalid filter: '{filter}'. Use: done, todo, in-progress, or not-done.");
            return;
        }
    }

    List<TaskItem> result = filtered.ToList();
    if (result.Count == 0)
    {
        Console.WriteLine("No tasks found.");
        return;
    }

    foreach (var t in result)
    {
        Console.WriteLine($"[{t.Id}] ({t.Status}) {t.Description} | Created: {t.CreatedAt} | Updated: {t.UpdatedAt}");
    }
}

static void ShowHelp()
{
    Console.WriteLine("""
        Usage:
          task-cli add "description"
          task-cli update <id> "new description"
          task-cli delete <id>
          task-cli mark-in-progress <id>
          task-cli mark-done <id>
          task-cli list [done|todo|in-progress|not-done]
        """);
}

class TaskItem
{
    public int Id { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "todo";
    public string CreatedAt { get; set; } = string.Empty;
    public string UpdatedAt { get; set; } = string.Empty;
    //c
}