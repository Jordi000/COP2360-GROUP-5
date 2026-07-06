using System;
using System.Collections.Generic;
using System.Linq;

namespace DictionaryAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // Dictionary with a key and multiple values
            Dictionary<string, List<string>> students = new Dictionary<string, List<string>>();

            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n===== Dictionary Menu =====");
                Console.WriteLine("1. Populate Dictionary");
                Console.WriteLine("2. Display Dictionary");
                Console.WriteLine("3. Remove a Key");
                Console.WriteLine("4. Add a New Key and Value");
                Console.WriteLine("5. Add a Value to an Existing Key");
                Console.WriteLine("6. Sort and Display Keys");
                Console.WriteLine("7. Exit");
                Console.Write("Choose an option: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        // Populate Dictionary
                        students.Clear();

                        students.Add("John", new List<string> { "Math", "Science" });
                        students.Add("Maria", new List<string> { "English", "History" });
                        students.Add("David", new List<string> { "Computer Science" });

                        Console.WriteLine("Dictionary populated successfully.");
                        break;

                    case "2":
                        // Display Dictionary using foreach enumeration
                        Console.WriteLine("\nDictionary Contents:");

                        foreach (KeyValuePair<string, List<string>> item in students)
                        {
                            Console.Write(item.Key + ": ");

                            foreach (string subject in item.Value)
                            {
                                Console.Write(subject + " ");
                            }

                            Console.WriteLine();
                        }
                        break;

                    case "3":
                        // Remove Key
                        Console.Write("Enter key to remove: ");
                        string removeKey = Console.ReadLine();

                        if (students.Remove(removeKey))
                            Console.WriteLine("Key removed.");
                        else
                            Console.WriteLine("Key not found.");

                        break;

                    case "4":
                        // Add New Key and Value
                        Console.Write("Enter new key: ");
                        string newKey = Console.ReadLine();

                        Console.Write("Enter value: ");
                        string newValue = Console.ReadLine();

                        if (!students.ContainsKey(newKey))
                        {
                            students.Add(newKey, new List<string> { newValue });
                            Console.WriteLine("New key added.");
                        }
                        else
                        {
                            Console.WriteLine("Key already exists.");
                        }

                        break;

                    case "5":
                        // Add Value to Existing Key
                        Console.Write("Enter existing key: ");
                        string existingKey = Console.ReadLine();

                        if (students.ContainsKey(existingKey))
                        {
                            Console.Write("Enter value to add: ");
                            string value = Console.ReadLine();

                            students[existingKey].Add(value);

                            Console.WriteLine("Value added.");
                        }
                        else
                        {
                            Console.WriteLine("Key not found.");
                        }

                        break;

                    case "6":
                        // Sort Keys
                        Console.WriteLine("\nSorted Dictionary:");

                        foreach (string key in students.Keys.OrderBy(k => k))
                        {
                            Console.Write(key + ": ");

                            foreach (string value in students[key])
                            {
                                Console.Write(value + " ");
                            }

                            Console.WriteLine();
                        }

                        break;

                    case "7":
                        exit = true;
                        Console.WriteLine("Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
        }
    }
}