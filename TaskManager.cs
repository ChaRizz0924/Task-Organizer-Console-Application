using System;
using System.Collections.Generic;
using System.IO;

// TaskManager ga-handle sa logic, collections, delegates, events, file I/O
// gi-implement ang interface gamit ang generics
namespace TaskOrganizerApp
{
    public class TaskManager : ITaskOperations<TaskItem>
    {
        private List<TaskItem> tasks = new List<TaskItem>();   // Generic collection (List)
        private int idCounter = 1;

        // Delegate declaration paras task events
        public delegate void TaskEventHandler(string message);

        // Event triggered on successful operations
        public event TaskEventHandler TaskEvent;

        public TaskManager()
        {
            // lambda expression
            TaskEvent += msg => Console.WriteLine("\n[EVENT] " + msg);

            LoadFromFile(); // Load tasks at startup
        }

        // Add new task
        public void AddTask(TaskItem item)
        {
            tasks.Add(item);
            TaskEvent?.Invoke($"\nTask '{item.Title}' added.");
            SaveToFile();
        }

        // Remove task by ID
        public void RemoveTask(int id)
        {
            TaskItem task = GetTask(id);
            if (task != null)
            {
                tasks.Remove(task);
                TaskEvent?.Invoke($"\nTask '{task.Title}' removed.");
                SaveToFile();
            }
            else
            {
                TaskEvent?.Invoke($"\nTask with ID {id} not found.");
            }
        }

        // Search task by ID
        public TaskItem GetTask(int id)
        {
            return tasks.Find(t => t.Id == id); // Lambda expression
        }

        // Return all tasks
        public List<TaskItem> GetAllTasks()
        {
            return tasks;
        }

        // Mark a task as complete
        public void CompleteTask(int id)
        {
            TaskItem task = GetTask(id);
            if (task != null)
            {
                task.IsCompleted = true;
                TaskEvent?.Invoke($"Task '{task.Title}' marked as complete.");
                SaveToFile();
            }
            else
            {
                TaskEvent?.Invoke($"Task with ID {id} not found.");
            }
        }

        // Handle file saving
        private void SaveToFile()
        {
            using (StreamWriter writer = new StreamWriter("tasks.txt"))
            {
                foreach (var task in tasks)
                {
                    writer.WriteLine($"{task.Id}|{task.Title}|{task.Description}|{task.Deadline}|{task.IsCompleted}");
                }
            }
        }

        // Handle file loading
        private void LoadFromFile()
        {
            if (!File.Exists("tasks.txt")) return;

            foreach (var line in File.ReadAllLines("tasks.txt"))
            {
                string[] parts = line.Split('|');
                TaskItem task = new TaskItem(
                    int.Parse(parts[0]),
                    parts[1],
                    parts[2],
                    DateTime.Parse(parts[3])
                );
                task.IsCompleted = bool.Parse(parts[4]);
                tasks.Add(task);
                idCounter = task.Id + 1;
            }
        }

        // Console Menu Loop
        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\n|==== TASK ORGANIZER ====|");
                Console.WriteLine("|    1. Add Task         |");
                Console.WriteLine("|    2. View Tasks       |");
                Console.WriteLine("|    3. Complete Task    |");
                Console.WriteLine("|    4. Remove Task      |");
                Console.WriteLine("|    5. Exit             |");
                Console.WriteLine("|========================|");
                Console.Write("Choose: ");

                try
                {
                    int choice = int.Parse(Console.ReadLine());

                    switch (choice)
                    {
                        case 1: AddTaskMenu(); 
                        break;

                        case 2: DisplayTasks(); 
                        break;

                        case 3: CompleteTaskMenu(); 
                        break;

                        case 4: RemoveTaskMenu(); 
                        break;

                        case 5: return;

                        default: Console.WriteLine("Invalid choice, try again and choose from the choices."); 
                        break;
                    }
                }
                catch
                {
                    Console.WriteLine("Input error, try again."); // Exception handling
                }
            }
        }

        // Add task menu
        private void AddTaskMenu()
        {
            Console.Write("Title: ");
            string title = Console.ReadLine();

            Console.Write("Description: ");
            string desc = Console.ReadLine();

            Console.Write("Deadline (MM/DD/YYYY): ");
            DateTime deadline = DateTime.Parse(Console.ReadLine());

            AddTask(new TaskItem(idCounter++, title, desc, deadline));
        }

        //View task menu
        private void DisplayTasks()
        {
            Console.WriteLine("\nYour Tasks:");
            foreach (var task in tasks)
                Console.WriteLine(task);
        }

        //Complete task menu
        private void CompleteTaskMenu()
        {
            Console.Write("Enter Task ID: ");
            int id = int.Parse(Console.ReadLine());
            CompleteTask(id);
        }

        //Remove task menu
        private void RemoveTaskMenu()
        {
            Console.Write("Enter Task ID: ");
            int id = int.Parse(Console.ReadLine());
            RemoveTask(id);
        }
    }
}
