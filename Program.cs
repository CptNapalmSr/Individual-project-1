using System;
using System.Globalization;
using TodoApp;
#nullable disable

class Program
{
    static TaskManager manager = new TaskManager();

    static void Main()
    {
        manager.Load();
        bool running = true;

        while (running)
        {
            Console.Clear();
            Console.WriteLine("====== TODO LIST ======");
            Console.WriteLine("1. Show tasks by date");
            Console.WriteLine("2. Show tasks by project");
            Console.WriteLine("3. Add task");
            Console.WriteLine("4. Edit task");
            Console.WriteLine("5. Mark task as done");
            Console.WriteLine("6. Remove task");
            Console.WriteLine("7. Save and Quit");
            Console.Write("Choose option: ");

            switch (Console.ReadLine())
            {
                case "1": ShowTasks(manager.SortByDate()); break;
                case "2": ShowTasks(manager.SortByProject()); break;
                case "3": AddTask(); break;
                case "4": EditTask(); break;
                case "5": MarkDone(); break;
                case "6": RemoveTask(); break;
                case "7": manager.Save(); running = false; break;
                default: Console.WriteLine("Invalid choice."); break;
            }
        }
    }

    static void ShowTasks(IEnumerable<TaskItem> tasks)
    {
        Console.Clear();
        int i = 1;
        foreach (var t in tasks)
        {
            Console.WriteLine($"{i}. {t}");
            i++;
        }
        Console.WriteLine("\nPress ENTER to continue...");
        Console.ReadLine();
    }

    static void AddTask()
    {
        Console.Clear();
        Console.Write("Title: ");
        string title = Console.ReadLine();

        Console.Write("Due date (YYYY-MM-DD): ");
        DateTime due = DateTime.Parse(Console.ReadLine());

        Console.Write("Project: ");
        string project = Console.ReadLine();

        manager.AddTask(new TaskItem { Title = title, DueDate = due, Project = project });

        Console.WriteLine("Task added!");
        Console.ReadLine();
    }

    static void EditTask()
    {
        Console.Clear();
        ShowTasks(manager.Tasks);
        Console.Write("Select task number to edit: ");
        int index = int.Parse(Console.ReadLine()) - 1;

        Console.Write("New title: ");
        string title = Console.ReadLine();

        Console.Write("New due date (YYYY-MM-DD): ");
        DateTime due = DateTime.Parse(Console.ReadLine());

        Console.Write("New project: ");
        string project = Console.ReadLine();

        manager.EditTask(index, title, due, project);

        Console.WriteLine("Task updated!");
        Console.ReadLine();
    }

    static void MarkDone()
    {
        Console.Clear();
        ShowTasks(manager.Tasks);
        Console.Write("Select task number to mark as done: ");
        int index = int.Parse(Console.ReadLine()) - 1;

        manager.MarkDone(index);

        Console.WriteLine("Task marked as done!");
        Console.ReadLine();
    }

    static void RemoveTask()
    {
        Console.Clear();
        ShowTasks(manager.Tasks);
        Console.Write("Select task number to remove: ");
        int index = int.Parse(Console.ReadLine()) - 1;

        manager.RemoveTask(index);

        Console.WriteLine("Task removed!");
        Console.ReadLine();
    }
}

