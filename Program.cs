using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Project1_Database
{
    // The Data Structure
    class Person
    {
        public string Name { get; set; }
        public string LastName { get; set; }
        public double GrossIncome { get; set; }
        public string MaritalStatus { get; set; }

        public override string ToString()
        {
            return $"{Name},{LastName},{GrossIncome},{MaritalStatus}";
        }
    }

    class Program
    {
        static string filePath = "database.txt";

        static void Main(string[] args)
        {
            bool running = true;
            while (running)
            {
                Console.WriteLine("\n--- Project 1: Database Menu ---");
                Console.WriteLine("1. Add New Record");
                Console.WriteLine("2. View All Records (Sorted by Name)");
                Console.WriteLine("3. Search for a Record");
                Console.WriteLine("4. Calculate Average Gross Income");
                Console.WriteLine("5. Exit");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": AddRecord(); break;
                    case "2": ShowSorted(); break;
                    case "3": SearchRecord(); break;
                    case "4": ShowAverage(); break;
                    case "5": running = false; break;
                    default: Console.WriteLine("Invalid option."); break;
                }
            }
        }

        // 1 & 2: Store and Append Data
        static void AddRecord()
        {
            Person p = new Person();
            Console.Write("Enter First Name: "); p.Name = Console.ReadLine();
            Console.Write("Enter Last Name: "); p.LastName = Console.ReadLine();
            Console.Write("Enter Gross Income: "); p.GrossIncome = double.Parse(Console.ReadLine());
            Console.Write("Enter Marital Status: "); p.MaritalStatus = Console.ReadLine();

            using (StreamWriter sw = new StreamWriter(filePath, true))
            {
                sw.WriteLine(p.ToString());
            }
            Console.WriteLine("Record saved successfully!");
        }

        // 3: Retrieve and Sort Ascending
        static void ShowSorted()
        {
            if (!File.Exists(filePath)) { Console.WriteLine("No data found."); return; }

            var people = File.ReadAllLines(filePath)
                .Select(line => line.Split(','))
                .Select(parts => new Person
                {
                    Name = parts[0],
                    LastName = parts[1],
                    GrossIncome = double.Parse(parts[2]),
                    MaritalStatus = parts[3]
                })
                .OrderBy(p => p.Name) // Ascending Sort
                .ToList();

            Console.WriteLine("\n--- Records (Sorted) ---");
            people.ForEach(p => Console.WriteLine($"{p.Name} {p.LastName} | Income: {p.GrossIncome:C} | Status: {p.MaritalStatus}"));
        }

        // 4: Search for Specific Record
        static void SearchRecord()
        {
            Console.Write("Enter Last Name to search: ");
            string query = Console.ReadLine().ToLower();

            var matches = File.ReadAllLines(filePath)
                .Where(line => line.ToLower().Contains(query));

            Console.WriteLine("\nSearch Results:");
            foreach (var match in matches) Console.WriteLine(match);
        }

        // 5: Calculate Average Gross Income
        static void ShowAverage()
        {
            if (!File.Exists(filePath)) return;

            var incomes = File.ReadAllLines(filePath)
                .Select(line => double.Parse(line.Split(',')[2]));

            if (incomes.Any())
                Console.WriteLine($"\nAverage Gross Income: {incomes.Average():C}");
        }
    }
}