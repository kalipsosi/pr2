using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> tasks = new List<string>();

        while (true)
        {
            Console.WriteLine("\nКоманды: add, remove, list, exit");
            Console.Write("Введите команду: ");
            string command = Console.ReadLine();

            if (command == "exit")
            {
                Console.WriteLine("Выход из программы...");
                break;
            }

            if (command == "add")
            {
                Console.Write("Введите задачу: ");
                string task = Console.ReadLine();
                if (task != "")
                {
                    tasks.Add(task);
                    Console.WriteLine("Задача добавлена!");
                }
                else
                {
                    Console.WriteLine("Ошибка: задача пустая!");
                }
            }
            else if (command == "remove")
            {
                Console.Write("Введите задачу для удаления: ");
                string task = Console.ReadLine();
                if (tasks.Contains(task))
                {
                    tasks.Remove(task);
                    Console.WriteLine("Задача удалена!");
                }
                else
                {
                    Console.WriteLine("Ошибка: задача не найдена!");
                }
            }
            else if (command == "list")
            {
                Console.WriteLine("Список задач:");
                foreach (string t in tasks)
                {
                    Console.WriteLine("- " + t);
                }
                if (tasks.Count == 0)
                {
                    Console.WriteLine("(пусто)");
                }
            }
            else
            {
                Console.WriteLine("Неизвестная команда!");
            }
        }
    }
}
