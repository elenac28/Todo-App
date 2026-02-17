using TodoApp.Services;

var todoService = new TodoService();
bool running = true;

while (running)
{
    Console.Clear();
    Console.WriteLine("=== Todo App ===");
    Console.WriteLine("1. Add Task");
    Console.WriteLine("2. View Tasks");
    Console.WriteLine("3. Mark Task as Complete");
    Console.WriteLine("4. Delete Task");
    Console.WriteLine("5. Show Data File Location");
    Console.WriteLine("6. Exit");
    Console.Write("Choose an option: ");

    var input = Console.ReadLine();

    switch (input)
    {
        case "1":
            todoService.AddTask();
            break;
        case "2":
            Console.WriteLine("Filter (all/active/completed): ");
            var filter = Console.ReadLine() ?? "all";
            todoService.ViewTasks(filter);
            break;
        case "3":
            todoService.MarkComplete();
            break;
        case "4":
            todoService.DeleteTask();
            break;
        case "5":
            todoService.ShowDataFileLocation();
            break;
        case "6":
            running = false;
            break;
        default:
            Console.WriteLine("\nInvalid option. please try again.");
            break;
    }

    if (running)
    {
        Console.WriteLine("\nPress Enter to continue...");
        Console.ReadKey();
    }
}
