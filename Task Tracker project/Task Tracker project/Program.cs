using System;
using System.ComponentModel;

namespace Task_Tracker_project
{
    internal class Program
    {            
         static int choice1 = 0;
       public static string[] tasks = new string[10];
        
        static void Main(string[] args)
        {
            Console.WriteLine("\t\t\t\t\t===================================");
            Console.WriteLine("\t\t\t\t\t=====welcome to my task traker=====");
            Console.WriteLine("\t\t\t\t\t===================================");
            Console.Write("Enter (0) To View List Choices: ");

             while (true)
            { 
             string choice = Console.ReadLine();
            switch (choice)
            {
                case "0":
                        print_options();
                        break;
                    case "1":
                    AddTask();
                    print_options();
                        break;
                case "2":
                   RemoveTask();
                        print_options();
                        break;
                case "3":
                    ViewAllTasks();
                        print_options();
                        break;
                case "4":
                    ViewCompletedTasks();
                        print_options();
                        break;
                case "5":
                    Console.WriteLine("You have selected to exit the program.");
                    Environment.Exit(0);
                    break;
                default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        Environment.Exit(0);
                        break;
                }                   
                


}

        }
        private  static void print_options()
        {
            Console.WriteLine("\n1. Add Task");
            Console.WriteLine("2. Remove Tasks");
            Console.WriteLine("3. View All Tasks");
            Console.WriteLine("4. Completed Tasks");
            Console.WriteLine("5. Exit");
            Console.Write("Please enter your new choice: ");
        }
        private static void AddTask()
        {
            Console.Write("Adding a new task.= ");
            string choice_add = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(choice_add))
            {
                throw new ArgumentException(); 
            }
                tasks[choice1] = choice_add;
            Console.WriteLine("=========================================.");

            Console.WriteLine($"========= {choice1 + 1}.Task added: {choice_add} ==========");
            Console.WriteLine("=========================================.");

            choice1++;
            Console.Write("\n select new other choices..\n");
        }
        private static void RemoveTask()
        {
            Console.Write("what task need to remove.?= ");
            string task = Console.ReadLine();
            int taskIndex = Array.IndexOf(tasks, task);
            if (taskIndex >= 0)
            {
                tasks[taskIndex] = null;
                Console.WriteLine($"Task '{task}' removed successfully.");
            }
            else
            {
                Console.WriteLine($"Task '{task}' not found.");
            }
        }
        private static void ViewAllTasks()
        {
            Console.WriteLine("\t\t\t\t\t\t=============================");
            Console.WriteLine("\t\t\t\t\t\t======Viewing all tasks======");
            Console.WriteLine("\t\t\t\t\t\t=============================\n");
            for (int i = 0; i < tasks.Length; i++)
            {
                    Console.WriteLine($"\t\t\t\t\t\tTask {i + 1}: {tasks[i]}");
            }
        }

        private static void ViewCompletedTasks()
        {
            Console.Write("Any name completed tasks.?= ");
            string task = Console.ReadLine();
            int taskIndex = Array.IndexOf(tasks, task);
            tasks[taskIndex] = tasks[taskIndex]+ "  => completed";
            Console.Write("Task marked as completed successfully.\n\n Select new other choices =");
        }
    }    }
