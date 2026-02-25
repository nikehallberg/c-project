using System;
using System.Collections.Generic;
using System.Linq;

namespace TodoListApp
{
    public class Task
    {
        public int Id { get; set;  }
        public string Title { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedDate { get; set; }

        public Task(int id, string title)
    {
        Id = id;
        Title = title;
        IsCompleted = false;
        CreatedDate = DateTime.Now;
    }

    public override string ToString()
    {
        string status = IsCompleted ? "[✓]" : "[ ]";
        return $"{Id}. {status} {Title} (Created: {CreatedDate.ToShortDateString()})";
    }
}
    public class TaskManager
    {
        private List<Task> tasks;
        private int nextId;

        public TaskManager()
        {
            tasks = new List<Task>();
            nextId = 1;
        }

        public void AddTask(string title)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                Console.WriteLine("Task title cannot be empty!");
                return;
            }
            var task = new Task(nextId++, title);
            tasks.Add(task);
            Console.WriteLine($"Task '{title}' added successfully!");
        }
        public void DisplayTasks()
        {
            if (tasks.Count == 0)
            {
                Console.WriteLine("No tasks found.");
                return;
            }

            Console.WriteLine("\n--- Your Tasks ---");
            foreach (var task in tasks)
            {
                Console.WriteLine(task.ToString());
            }
        }
        public void CompleteTask(int id)
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                task.IsCompleted = true;
                Console.WriteLine($"Task '{task.Title}' marked as completed!");
            }
            else
            {
                Console.WriteLine("Task not found!");
            }
        }
        public void RemoveTask(int id)
        {
        {
            var task = tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                tasks.Remove(task);
                Console.WriteLine($"Task '{task.Title}' removed!");
            }
            else
            {
                Console.WriteLine("Task not found!");
            }
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
            var taskManager = new TaskManager();
            bool running = true;

            Console.WriteLine("=== TO-DO LIST MANAGER ===");

            while (running)
            {
                ShowMenu();
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter task title: ");
                        var title = Console.ReadLine();
                        taskManager.AddTask(title);
                        break;

                    case "2":
                        taskManager.DisplayTasks();
                        break;

                    case "3":
                        Console.Write("Enter task ID to complete: ");
                        if (int.TryParse(Console.ReadLine(), out int completeId))
                        {
                            taskManager.CompleteTask(completeId);
                        }
                        else
                        {
                            Console.WriteLine("Invalid ID!");
                        }
                        break;

                    case "4":
                        Console.Write("Enter task ID to remove: ");
                        if (int.TryParse(Console.ReadLine(), out int removeId))
                        {
                            taskManager.RemoveTask(removeId);
                        }
                        else
                        {
                            Console.WriteLine("Invalid ID!");
                        }
                        break;

                    case "5":
                        running = false;
                        Console.WriteLine("Goodbye!");
                        break;
                    
                    default:
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
                if (running)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                    Console.Clear();
                }
                }
            }
        }
        static void ShowMenu()
        {
            Console.WriteLine("\n--- MENU ---");
            Console.WriteLine("1. Add Task");
            Console.WriteLine("2. View Tasks");
            Console.WriteLine("3. Complete Task");
            Console.WriteLine("4. Remove Task");
            Console.WriteLine("5. Exit");
            Console.Write("Choose an option: ");
        }
    }
}


/* dotnet run */