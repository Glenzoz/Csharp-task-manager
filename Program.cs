using System;
using System.Collections.Generic;

class TaskItem
{
    public string Name { get; set; }
    public bool Completed { get; set; }
}

class Program
{
    static List<TaskItem> tasks = new List<TaskItem>();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n--- Task Manager ---");
            Console.WriteLine("1. Add Task");
            Console.WriteLine("2. View Tasks");
            Console.WriteLine("3. Mark Task Complete");
            Console.WriteLine("4. Exit");
            Console.Write("Choose an option: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddTask();
                    break;
                case "2":
                    ViewTasks();
                    break;
                case "3":
                    CompleteTask();
                    break;
                case "4":
                    return;
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    static void AddTask()
    {
        Console.Write("Enter task name: ");
        string name = Console.ReadLine();
        tasks.Add(new TaskItem { Name = name, Completed = false });
        Console.WriteLine("Task added.");
    }

    static void ViewTasks()
    {
        if (tasks.Count == 0)
        {
            Console.WriteLine("No tasks yet.");
            return;
        }

        for (int i = 0; i < tasks.Count; i++)
        {
            string status = tasks[i].Completed ? "[Done]" : "[Pending]";
            Console.WriteLine($"{i + 1}. {tasks[i].Name} {status}");
        }
    }

    static void CompleteTask()
    {
        ViewTasks();
        Console.Write("Enter task number to complete: ");

        if (int.TryParse(Console.ReadLine(), out int num))
        {
            if (num > 0 && num <= tasks.Count)
            {
                tasks[num - 1].Completed = true;
                Console.WriteLine("Task marked complete.");
            }
        }
    }
}