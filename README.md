# TodoApp (C# / .NET)

A console-based to-do list application built with C# and .NET using a clean service-layer architecture and persistent JSON storage. This project demonstrates object-oriented design, separation of concerns, and file persistence in a structured console application.

---

## Features

- Add new tasks
- View all tasks
- Mark tasks complete or incomplete
- Delete tasks
- Persistent storage using JSON (automatic save/load)
- Clean console-based user interface
- Service-layer architecture separating business logic and storage logic

---

## Technologies Used

- C#
- .NET
- System.Text.Json
- Object-Oriented Programming (OOP)
- Console Application Architecture
- Service Layer Design Pattern

---

## How It Works

Tasks are stored in memory using a `List<TodoItem>` and persisted to a JSON file located at:

```
%LOCALAPPDATA%\TodoApp\todos.json
```

When the application starts, it automatically loads any previously saved tasks. Any changes made during runtime are immediately saved to ensure data persistence.

The application uses a structured architecture:

- **Models** define the data structure
- **Services** handle business logic and file persistence
- **Program.cs** manages user interaction and application flow

---

## How to Run

### Prerequisites

- .NET SDK installed (version 6 or later recommended)

Verify installation:

```
dotnet --version
```

### Steps

Clone the repository:

```
git clone https://github.com/elenac28/TodoApp.git
```

Navigate to the project directory:

```
cd TodoApp
```

Run the application:

```
dotnet run
```

---

## Example Usage

```
=== Todo App ===
1. Add Task
2. View Tasks
3. Mark Complete
4. Delete Task
5. Show Data File Location
6. Exit
```

---

## Project Structure

```
TodoApp/
│
├── Program.cs
├── Models/
│   └── TodoItem.cs
├── Services/
│   ├── TodoService.cs
│   └── StorageService.cs
├── TodoApp.csproj
└── README.md
```

---

## What I Learned

This project helped reinforce important C# and .NET development concepts, including:

- Service-layer architecture and separation of concerns
- Class design and object-oriented programming
- Working with collections (`List<T>`)
- JSON serialization and file persistence
- Input validation and error handling
- Structuring maintainable console applications

---

## Future Improvements

- Add task priority levels
- Add due dates and filtering
- Add search functionality
- Export tasks to CSV
- Build a graphical user interface (GUI)
- Convert to a REST API using ASP.NET Core

---

## Author

Elena Cole  
Computer Science Graduate  
GitHub: https://github.com/elenac28
