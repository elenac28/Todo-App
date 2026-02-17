using TodoApp.Models;

namespace TodoApp.Services;

public class TodoService
{
    private readonly StorageService _storage;
    private readonly List<TodoItem> _todos;

    public TodoService()
    {
        _storage = new StorageService();
        _todos = _storage.Load<List<TodoItem>>();
    }

    public void AddTask()
    {
        Console.Write("\nEnter task title: ");
        var title = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(title))
        {
            Console.WriteLine("\nTask title cannot be empty.");
            return;
        }

        _todos.Add(new TodoItem
        {
            Title = title,
            IsComplete = false,
            CreatedAt = DateTime.Now
        });

        _storage.Save(_todos);
        Console.WriteLine("\nTask added!");
    }

    public void ViewTasks()
    {
        if (_todos.Count == 0)
        {
            Console.WriteLine("\nNo tasks found.");
            return;
        }

        Console.WriteLine("\nYour Tasks:");
        for (int i = 0; i < _todos.Count; i++)
        {
            var status = _todos[i].IsComplete ? "[X]" : "[ ]";
            Console.WriteLine($"{i + 1}. {status} {_todos[i].Title} (Created: {_todos[i].CreatedAt:g})");
        }
    }

    public void MarkComplete()
    {
        if (_todos.Count == 0)
        {
            Console.WriteLine("\nNo tasks to mark as complete.");
            return;
        }

        ViewTasks();
        Console.Write("\nEnter task number to mark as complete: ");

        if (!int.TryParse(Console.ReadLine(), out int choice))
        {
            Console.WriteLine("\nInvalid number.");
            return;
        }

        int index = choice - 1;
        if (index < 0 || index >= _todos.Count)
        {
            Console.WriteLine("\nInvalid task number.");
            return;
        }

        _todos[index].IsComplete = !_todos[index].IsComplete;
        _storage.Save(_todos);

        Console.WriteLine(_todos[index].IsComplete
            ? "Task marked complete!"
            : "Task marked incomplete!");
    }

    public void DeleteTask()
    {
        if (_todos.Count == 0)
        {
            Console.WriteLine("\nNo tasks to delete.");
            return;
        }

        ViewTasks();
        Console.Write("\nEnter task number to delete: ");

        if(!int.TryParse(Console.ReadLine(), out int choice))
        {
            Console.WriteLine("\nInvalid number.");
            return;
        }

        int index = choice - 1;
        if (index < 0 || index >= _todos.Count)
        {
            Console.WriteLine("\nTask not found.");
            return;
        }

        var toDelete = _todos[index];
        Console.Write($"\nAre you sure you want to delete '{toDelete.Title}'? (y/n): ");
        var confirm = Console.ReadLine()?.Trim().ToLower();

        if (confirm == "y" || confirm == "yes")
        {
            _todos.RemoveAt(index);
            _storage.Save(_todos);
            Console.WriteLine("\nTask deleted!");
        }
        else
        {
            Console.WriteLine("\nTask deletion cancelled.");
        }
    }

    public void ShowDataFileLocation()
    {
        Console.WriteLine($"/Saving to: {_storage.GetFilePath()}");
    }

    public void ViewTasks(string filter)
    {
        IEnumerable<TodoItem> items = _todos;

        filter = filter.ToLower().Trim();

        if (filter == "active")
        {
            items = _todos.Where(t => !t.IsComplete);
        }else if (filter == "completed")
        {
            items = _todos.Where(t => t.IsComplete);
        }

        var list = items.ToList();

        if (list.Count == 0)
        {
            Console.WriteLine("\nNo tasks found for that filter.");
            return;
        }

        Console.WriteLine($"\n=== Tasks ({filter}) ===");
        for (int i = 0; i < list.Count; i++)
        {
            var t = list[i];
            var status = t.IsComplete ? "[X]" : "[ ]";
            Console.WriteLine($"{i + 1}. {status} {t.Title} (Created: {t.CreatedAt:g})");
        }
    }
}