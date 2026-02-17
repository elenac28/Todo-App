
namespace TodoApp.Models;
public class TodoItem
{
    public string Title { get; set; } = "";
    public bool IsComplete { get; set; }
    public DateTime CreatedAt { get; set; }
}